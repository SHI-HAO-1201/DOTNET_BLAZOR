using BlazorXe_Xemay.Features.Shared;
using BlazorXe_Xemay.Features.TaiKhoan;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using DonHangEntity = BlazorXe_Xemay.Features.TaiKhoan.DonHang;

namespace BlazorXe_Xemay.Features.Admin;

public sealed record DashboardThongKe(
    int SoXe,
    int DonChoXacNhan,
    int KhachHang,
    int YeuCauBaoHanh,
    decimal DoanhThu,
    IReadOnlyList<RevenueChartPoint> DoanhThuTheoNgay,
    IReadOnlyList<RevenueChartPoint> DoanhThuTheoThang,
    IReadOnlyList<DonHangEntity> DonHangMoiNhat);

public sealed record RevenueChartPoint(string Label, decimal Amount, double HeightPercent);

public sealed class DichVuQuanTri(
    IDbContextFactory<AppDbContext> dbFactory,
    UserManager<AppUser> userManager,
    RoleManager<IdentityRole<int>> roleManager,
    DichVuPhanQuyen permissionService)
{
    public async Task<DashboardThongKe> LayThongKeAsync(IReadOnlyCollection<int>? branchIds = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var orders = db.DonHangs.AsQueryable();
        if (branchIds is not null)
        {
            orders = orders.Where(x => branchIds.Contains(x.ChiNhanhId ?? 0));
        }

        var completedOrders = orders.Where(x => x.TrangThai == "HoanThanh");
        var nowUtc = DateTime.UtcNow;
        var vietnamTimeZone = LayMuiGioVietNam();
        var nowVietnam = TimeZoneInfo.ConvertTimeFromUtc(nowUtc, vietnamTimeZone);
        var monthStartVietnam = new DateTime(nowVietnam.Year, nowVietnam.Month, 1);
        var yearStartVietnam = new DateTime(nowVietnam.Year, 1, 1);
        var monthStartUtc = TimeZoneInfo.ConvertTimeToUtc(monthStartVietnam, vietnamTimeZone);
        var yearStartUtc = TimeZoneInfo.ConvertTimeToUtc(yearStartVietnam, vietnamTimeZone);
        var revenueByDay = await completedOrders
            .Where(x => x.NgayTao >= monthStartUtc && x.NgayTao <= nowUtc)
            .Select(x => new { x.NgayTao, x.TongTien })
            .ToListAsync();
        var revenueByMonth = await completedOrders
            .Where(x => x.NgayTao >= yearStartUtc && x.NgayTao <= nowUtc)
            .Select(x => new { x.NgayTao, x.TongTien })
            .ToListAsync();
        var dailyAmounts = new decimal[DateTime.DaysInMonth(nowVietnam.Year, nowVietnam.Month)];
        foreach (var order in revenueByDay)
        {
            var orderDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(order.NgayTao, DateTimeKind.Utc), vietnamTimeZone);
            dailyAmounts[orderDate.Day - 1] += order.TongTien;
        }

        var monthlyAmounts = new decimal[12];
        foreach (var order in revenueByMonth)
        {
            var orderDate = TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(order.NgayTao, DateTimeKind.Utc), vietnamTimeZone);
            monthlyAmounts[orderDate.Month - 1] += order.TongTien;
        }

        var customerCount = branchIds is null
            ? await userManager.Users.CountAsync()
            : await orders.Select(x => x.NguoiDungId).Distinct().CountAsync();
        var warrantyRequests = db.YeuCauBaoHanhs.AsQueryable();
        if (branchIds is not null)
        {
            warrantyRequests = warrantyRequests.Where(x => x.DonHangId.HasValue
                && orders.Any(order => order.Id == x.DonHangId.Value));
        }

        var productCount = branchIds is null
            ? await db.XeMays.CountAsync(x => x.DangKinhDoanh)
            : await db.TonKhoChiNhanhs
                .Where(x => branchIds.Contains(x.ChiNhanhId) && x.SoLuong > 0)
                .Select(x => x.XeMayId).Distinct()
                .Join(db.XeMays.Where(x => x.DangKinhDoanh), id => id, product => product.Id, (id, _) => id)
                .CountAsync();

        return new DashboardThongKe(
            productCount,
            await orders.CountAsync(x => x.TrangThai == "ChoXacNhan"),
            customerCount,
            await warrantyRequests.CountAsync(x => x.TrangThai != "HoanThanh"),
            await completedOrders.SumAsync(x => (decimal?)x.TongTien) ?? 0,
            TaoDiemBieuDo(dailyAmounts, Enumerable.Range(1, dailyAmounts.Length).Select(day => day.ToString()).ToArray()),
            TaoDiemBieuDo(monthlyAmounts, ["T1", "T2", "T3", "T4", "T5", "T6", "T7", "T8", "T9", "T10", "T11", "T12"]),
            await orders.AsNoTracking().Include(x => x.ChiTiet)
                .OrderByDescending(x => x.NgayTao).Take(10).ToListAsync());
    }

    private static IReadOnlyList<RevenueChartPoint> TaoDiemBieuDo(decimal[] amounts, string[] labels)
    {
        var maximum = amounts.Length == 0 ? 0 : amounts.Max();
        return amounts.Select((amount, index) => new RevenueChartPoint(
            labels[index], amount, maximum == 0 ? 0 : (double)(amount / maximum * 100))).ToArray();
    }

    private static TimeZoneInfo LayMuiGioVietNam()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Asia/Ho_Chi_Minh");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("SE Asia Standard Time");
        }
    }

    public async Task<List<DonHangEntity>> LayDonHangAsync(IReadOnlyCollection<int>? branchIds = null)
    {
        await using var db = await dbFactory.CreateDbContextAsync();
        var orders = db.DonHangs.AsQueryable();
        if (branchIds is not null)
        {
            orders = orders.Where(x => branchIds.Contains(x.ChiNhanhId ?? 0));
        }

        return await orders.AsNoTracking().Include(x => x.ChiTiet)
            .OrderByDescending(x => x.NgayTao).ToListAsync();
    }

    public async Task CapNhatTrangThaiDonHangAsync(int orderId, string status)
    {
        var validStatuses = new HashSet<string>(StringComparer.Ordinal)
        {
            "ChoXacNhan", "ChoThanhToan", "DangXuLy", "DangGiao", "HoanThanh", "DaHuy", "DoiTra"
        };
        if (!validStatuses.Contains(status))
        {
            throw new InvalidOperationException("Trạng thái đơn hàng không hợp lệ.");
        }

        await using var db = await dbFactory.CreateDbContextAsync();
        var order = await db.DonHangs.SingleOrDefaultAsync(x => x.Id == orderId)
            ?? throw new InvalidOperationException("Không tìm thấy đơn hàng.");
        if (order.TrangThai == "DaHuy" || order.TrangThai == "HoanThanh")
        {
            throw new InvalidOperationException("Đơn hàng đã kết thúc, không thể thay đổi trạng thái.");
        }

        var transitions = new Dictionary<string, string[]>
        {
            ["ChoXacNhan"] = ["DangXuLy", "DaHuy"],
            ["ChoThanhToan"] = ["DangXuLy", "DaHuy"],
            ["DangXuLy"] = ["DangGiao", "DaHuy"],
            ["DangGiao"] = ["HoanThanh", "DoiTra"],
            ["DoiTra"] = ["DangXuLy", "DaHuy"]
        };
        if (!transitions.TryGetValue(order.TrangThai, out var allowed)
            || !allowed.Contains(status, StringComparer.Ordinal))
        {
            throw new InvalidOperationException("Trạng thái tiếp theo không phù hợp với quy trình hiện tại.");
        }

        if (status == "DaHuy")
        {
            throw new InvalidOperationException("Dùng thao tác hủy đơn để hoàn tồn kho an toàn.");
        }

        order.TrangThai = status;
        if (status == "HoanThanh")
        {
            var payment = await db.GiaoDichThanhToans.SingleOrDefaultAsync(x => x.DonHangId == orderId);
            if (payment is not null)
            {
                payment.TrangThai = "DaThuTien";
                payment.NgayThanhToan = DateTime.UtcNow;
            }
        }

        await db.SaveChangesAsync();
    }

    public async Task<List<AppUser>> LayNhanSuAsync()
    {
        var users = await userManager.Users.AsNoTracking().OrderBy(x => x.Email).ToListAsync();
        return users;
    }

    public async Task GanVaiTroAsync(int operatorId, int userId, string roleName, bool assign)
    {
        var role = await roleManager.FindByNameAsync(roleName);
        var user = await userManager.FindByIdAsync(userId.ToString());
        if (role is null || user is null)
        {
            throw new InvalidOperationException("Không tìm thấy tài khoản hoặc vai trò.");
        }

        if (user.Id == operatorId)
        {
            throw new InvalidOperationException("Không thể thay đổi vai trò của chính tài khoản đang đăng nhập.");
        }

        if (!assign && roleName == "QuanTriVien")
        {
            var admins = await userManager.GetUsersInRoleAsync(roleName);
            if (admins.Count <= 1)
            {
                throw new InvalidOperationException("Hệ thống phải duy trì ít nhất một quản trị viên.");
            }
        }

        var result = assign
            ? await userManager.AddToRoleAsync(user, roleName)
            : await userManager.RemoveFromRoleAsync(user, roleName);
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(x => x.Description)));
        }
    }

    public async Task<List<IdentityRole<int>>> LayVaiTrosAsync()
    {
        return await roleManager.Roles.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
    }

    public Task GanQuyenAsync(int roleId, int permissionId, bool allowed) =>
        permissionService.GanQuyenAsync(roleId, permissionId, allowed);
}
