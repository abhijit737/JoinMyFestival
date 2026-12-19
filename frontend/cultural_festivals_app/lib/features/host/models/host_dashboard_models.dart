class HostDashboardModel {
  final int totalFestivals;
  final int activeFestivals;
  final int totalBookings;
  final int upcomingEvents;
  final double grossRevenue;
  final double totalPlatformCommission;
  final double totalNetEarnings;
  final double pendingPayouts;
  final double availableForPayout;

  const HostDashboardModel({
    required this.totalFestivals,
    required this.activeFestivals,
    required this.totalBookings,
    required this.upcomingEvents,
    required this.grossRevenue,
    required this.totalPlatformCommission,
    required this.totalNetEarnings,
    required this.pendingPayouts,
    required this.availableForPayout,
  });

  factory HostDashboardModel.fromJson(Map<String, dynamic> json) {
    return HostDashboardModel(
      totalFestivals: json['totalFestivals'] as int,
      activeFestivals: json['activeFestivals'] as int,
      totalBookings: json['totalBookings'] as int,
      upcomingEvents: json['upcomingEvents'] as int,
      grossRevenue: (json['grossRevenue'] as num).toDouble(),
      totalPlatformCommission: (json['totalPlatformCommission'] as num).toDouble(),
      totalNetEarnings: (json['totalNetEarnings'] as num).toDouble(),
      pendingPayouts: (json['pendingPayouts'] as num).toDouble(),
      availableForPayout: (json['availableForPayout'] as num).toDouble(),
    );
  }
}

class HostPayoutModel {
  final String id;
  final double requestedAmount;
  final String currency;
  final String paymentProvider;
  final String status;
  final String requestedAt;

  const HostPayoutModel({
    required this.id,
    required this.requestedAmount,
    required this.currency,
    required this.paymentProvider,
    required this.status,
    required this.requestedAt,
  });

  factory HostPayoutModel.fromJson(Map<String, dynamic> json) {
    return HostPayoutModel(
      id: json['id'] as String,
      requestedAmount: (json['requestedAmount'] as num).toDouble(),
      currency: json['currency'] as String,
      paymentProvider: json['paymentProvider'] as String,
      status: json['status'] as String,
      requestedAt: json['requestedAt'] as String,
    );
  }
}
