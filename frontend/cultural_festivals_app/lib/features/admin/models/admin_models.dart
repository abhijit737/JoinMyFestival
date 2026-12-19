class AdminOverviewModel {
  final int totalUsers;
  final int totalHosts;
  final int pendingHostApprovals;
  final int totalFestivals;
  final int pendingFestivalApprovals;
  final int totalBookings;
  final int confirmedBookings;
  final double grossBookingVolume;
  final double totalPlatformRevenue;
  final double currentCommissionPercent;
  final int openDisputes;
  final int pendingPayoutRequests;

  const AdminOverviewModel({
    required this.totalUsers,
    required this.totalHosts,
    required this.pendingHostApprovals,
    required this.totalFestivals,
    required this.pendingFestivalApprovals,
    required this.totalBookings,
    required this.confirmedBookings,
    required this.grossBookingVolume,
    required this.totalPlatformRevenue,
    required this.currentCommissionPercent,
    required this.openDisputes,
    required this.pendingPayoutRequests,
  });

  factory AdminOverviewModel.fromJson(Map<String, dynamic> json) {
    return AdminOverviewModel(
      totalUsers: json['totalUsers'] as int,
      totalHosts: json['totalHosts'] as int,
      pendingHostApprovals: json['pendingHostApprovals'] as int,
      totalFestivals: json['totalFestivals'] as int,
      pendingFestivalApprovals: json['pendingFestivalApprovals'] as int,
      totalBookings: json['totalBookings'] as int,
      confirmedBookings: json['confirmedBookings'] as int,
      grossBookingVolume: (json['grossBookingVolume'] as num).toDouble(),
      totalPlatformRevenue: (json['totalPlatformRevenue'] as num).toDouble(),
      currentCommissionPercent: (json['currentCommissionPercent'] as num).toDouble(),
      openDisputes: json['openDisputes'] as int,
      pendingPayoutRequests: json['pendingPayoutRequests'] as int,
    );
  }
}

class AdminUserModel {
  final String userId;
  final String email;
  final String fullName;
  final String role;
  final bool isActive;
  final bool isSuspended;
  final String? suspendedReason;

  const AdminUserModel({
    required this.userId,
    required this.email,
    required this.fullName,
    required this.role,
    required this.isActive,
    required this.isSuspended,
    this.suspendedReason,
  });

  factory AdminUserModel.fromJson(Map<String, dynamic> json) {
    return AdminUserModel(
      userId: json['userId'] as String,
      email: json['email'] as String,
      fullName: json['fullName'] as String,
      role: json['role'] as String,
      isActive: json['isActive'] as bool,
      isSuspended: json['isSuspended'] as bool,
      suspendedReason: json['suspendedReason'] as String?,
    );
  }
}
