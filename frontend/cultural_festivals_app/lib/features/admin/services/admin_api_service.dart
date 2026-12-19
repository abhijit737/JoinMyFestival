import 'dart:convert';
import 'package:http/http.dart' as http;
import '../../../core/config/api_config.dart';
import '../models/admin_models.dart';

class AdminApiService {
  final http.Client _client;
  final String accessToken;

  AdminApiService({required this.accessToken, http.Client? client})
      : _client = client ?? http.Client();

  Map<String, String> get _headers => {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer $accessToken',
      };

  Future<AdminOverviewModel> getOverview() async {
    final res = await _client.get(Uri.parse('${ApiConfig.baseUrl}/admin/overview'), headers: _headers);
    if (res.statusCode != 200) throw Exception('Failed to load overview (${res.statusCode})');
    return AdminOverviewModel.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
  }

  Future<List<AdminUserModel>> getUsers({String? role}) async {
    final uri = Uri.parse('${ApiConfig.baseUrl}/admin/users')
        .replace(queryParameters: role != null ? {'role': role} : null);
    final res = await _client.get(uri, headers: _headers);
    if (res.statusCode != 200) throw Exception('Failed to load users (${res.statusCode})');
    final items = (jsonDecode(res.body) as Map<String, dynamic>)['items'] as List<dynamic>;
    return items.map((e) => AdminUserModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  Future<void> updateCommission(double percent) async {
    final res = await _client.put(
      Uri.parse('${ApiConfig.baseUrl}/admin/settings/commission'),
      headers: _headers,
      body: jsonEncode({'commissionPercent': percent}),
    );
    if (res.statusCode != 204) throw Exception('Failed to update commission');
  }

  Future<void> toggleUserSuspension(String userId, bool suspend, String? reason) async {
    final res = await _client.post(
      Uri.parse('${ApiConfig.baseUrl}/admin/users/$userId/suspend'),
      headers: _headers,
      body: jsonEncode({'suspend': suspend, 'reason': reason}),
    );
    if (res.statusCode != 204) throw Exception('Failed to update user status');
  }
}
