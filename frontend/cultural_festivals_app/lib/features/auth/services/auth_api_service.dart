import 'dart:convert';
import 'package:http/http.dart' as http;
import '../../../core/config/api_config.dart';

class AuthSession {
  final String userId;
  final String email;
  final String fullName;
  final String role;
  final String accessToken;
  final String refreshToken;

  const AuthSession({
    required this.userId,
    required this.email,
    required this.fullName,
    required this.role,
    required this.accessToken,
    required this.refreshToken,
  });

  factory AuthSession.fromJson(Map<String, dynamic> json) {
    return AuthSession(
      userId: json['userId'] as String,
      email: json['email'] as String,
      fullName: json['fullName'] as String,
      role: json['role'] as String,
      accessToken: json['accessToken'] as String,
      refreshToken: json['refreshToken'] as String,
    );
  }
}

class AuthApiService {
  final http.Client _client;

  AuthApiService({http.Client? client}) : _client = client ?? http.Client();

  Future<AuthSession> login(String email, String password) async {
    final res = await _client.post(
      Uri.parse('${ApiConfig.baseUrl}/auth/login'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({'email': email.trim(), 'password': password}),
    );

    if (res.statusCode != 200) {
      throw Exception('Login failed (${res.statusCode})');
    }

    return AuthSession.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
  }

  Future<AuthSession> register({
    required String email,
    required String password,
    required String firstName,
    required String lastName,
    required int role,
    String? country,
    String? city,
  }) async {
    final res = await _client.post(
      Uri.parse('${ApiConfig.baseUrl}/auth/register'),
      headers: {'Content-Type': 'application/json'},
      body: jsonEncode({
        'email': email.trim(),
        'password': password,
        'firstName': firstName.trim(),
        'lastName': lastName.trim(),
        'role': role,
        'preferredCurrency': 'USD',
        'country': country?.trim(),
        'city': city?.trim(),
      }),
    );

    if (res.statusCode != 201) {
      throw Exception('Registration failed (${res.statusCode})');
    }

    return AuthSession.fromJson(jsonDecode(res.body) as Map<String, dynamic>);
  }
}
