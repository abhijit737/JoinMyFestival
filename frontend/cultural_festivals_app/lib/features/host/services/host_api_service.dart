import 'dart:convert';
import 'package:http/http.dart' as http;
import '../../../core/config/api_config.dart';
import '../../discovery/models/discovery_models.dart';
import '../models/host_dashboard_models.dart';

class HostApiService {
  final http.Client _client;
  final String accessToken;

  HostApiService({required this.accessToken, http.Client? client})
      : _client = client ?? http.Client();

  Map<String, String> get _headers => {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer $accessToken',
      };

  Future<HostDashboardModel> getDashboard() async {
    final res = await _client.get(Uri.parse('${ApiConfig.baseUrl}/hosts/me/dashboard'), headers: _headers);
    if (res.statusCode != 200) throw Exception('Failed to load host dashboard');
    return HostDashboardModel.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
  }

  Future<List<FestivalSummaryModel>> getMyFestivals() async {
    final res = await _client.get(Uri.parse('${ApiConfig.baseUrl}/festivals/my'), headers: _headers);
    if (res.statusCode != 200) throw Exception('Failed to load festivals');
    final items = (jsonDecode(res.body) as Map<String, dynamic>)['items'] as List<dynamic>;
    return items.map((e) => FestivalSummaryModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  Future<List<HostPayoutModel>> getMyPayouts() async {
    final res = await _client.get(Uri.parse('${ApiConfig.baseUrl}/hosts/me/payouts'), headers: _headers);
    if (res.statusCode != 200) throw Exception('Failed to load payouts');
    final items = (jsonDecode(res.body) as Map<String, dynamic>)['items'] as List<dynamic>;
    return items.map((e) => HostPayoutModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  Future<void> requestPayout(double amount, String currency, int provider) async {
    final res = await _client.post(
      Uri.parse('${ApiConfig.baseUrl}/hosts/me/payouts'),
      headers: _headers,
      body: jsonEncode({
        'amount': amount,
        'currency': currency,
        'paymentProvider': provider,
      }),
    );
    if (res.statusCode != 201) throw Exception('Payout request failed');
  }

  Future<void> checkInTicket(String ticketCode) async {
    final res = await _client.post(
      Uri.parse('${ApiConfig.baseUrl}/bookings/check-in'),
      headers: _headers,
      body: jsonEncode({'ticketCode': ticketCode}),
    );
    if (res.statusCode != 200) throw Exception('Check-in failed (${res.statusCode})');
  }
}
