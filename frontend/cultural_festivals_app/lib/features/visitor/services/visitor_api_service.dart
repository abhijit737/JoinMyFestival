import 'dart:convert';
import 'package:http/http.dart' as http;
import '../../../core/config/api_config.dart';
import '../models/visitor_models.dart';

class VisitorApiService {
  final http.Client _client;
  final String accessToken;

  VisitorApiService({required this.accessToken, http.Client? client})
      : _client = client ?? http.Client();

  Map<String, String> get _headers => {
        'Content-Type': 'application/json',
        'Authorization': 'Bearer $accessToken',
      };

  Future<List<BookingModel>> getMyBookings() async {
    final res = await _client.get(Uri.parse('${ApiConfig.baseUrl}/bookings/my'), headers: _headers);
    if (res.statusCode != 200) throw Exception('Failed to load bookings');
    final items = (jsonDecode(res.body) as Map<String, dynamic>)['items'] as List<dynamic>;
    return items.map((e) => BookingModel.fromJson(e as Map<String, dynamic>)).toList();
  }

  Future<void> cancelBooking(String bookingId, String reason) async {
    final res = await _client.post(
      Uri.parse('${ApiConfig.baseUrl}/bookings/$bookingId/cancel'),
      headers: _headers,
      body: jsonEncode({'reason': reason}),
    );
    if (res.statusCode != 204) throw Exception('Cancellation failed (${res.statusCode})');
  }

  Future<void> submitReview(String bookingId, int rating, String? comment) async {
    final res = await _client.post(
      Uri.parse('${ApiConfig.baseUrl}/visitors/reviews'),
      headers: _headers,
      body: jsonEncode({'bookingId': bookingId, 'rating': rating, 'comment': comment}),
    );
    if (res.statusCode != 201) throw Exception('Review submission failed');
  }

  Future<VisitorProfileModel> getMyProfile() async {
    final res = await _client.get(Uri.parse('${ApiConfig.baseUrl}/visitors/me'), headers: _headers);
    if (res.statusCode != 200) throw Exception('Failed to load profile');
    return VisitorProfileModel.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
  }
}
