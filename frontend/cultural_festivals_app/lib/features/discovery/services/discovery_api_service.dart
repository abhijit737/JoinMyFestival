import 'dart:convert';
import 'package:http/http.dart' as http;
import '../../../core/config/api_config.dart';
import '../models/discovery_models.dart';

class DiscoveryApiService {
  final http.Client _client;

  DiscoveryApiService({http.Client? client}) : _client = client ?? http.Client();

  Future<HomeDiscoveryModel> getHomeDiscovery() async {
    final uri = Uri.parse('${ApiConfig.baseUrl}/discovery/home');
    final response = await _client.get(uri);

    if (response.statusCode != 200) {
      throw Exception('Failed to load discovery data (${response.statusCode})');
    }

    return HomeDiscoveryModel.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
  }

  Future<PagedFestivalResult> searchFestivals({
    String? searchTerm,
    String? country,
    String? city,
    int? categoryId,
    double? maxPrice,
    double? minRating,
    String sortBy = 'upcoming',
    int pageNumber = 1,
    int pageSize = 12,
  }) async {
    final queryParams = <String, String>{
      'sortBy': sortBy,
      'pageNumber': pageNumber.toString(),
      'pageSize': pageSize.toString(),
    };
    if (searchTerm != null && searchTerm.trim().isNotEmpty) {
      queryParams['searchTerm'] = searchTerm.trim();
    }
    if (country != null && country.trim().isNotEmpty) {
      queryParams['country'] = country.trim();
    }
    if (city != null && city.trim().isNotEmpty) {
      queryParams['city'] = city.trim();
    }
    if (categoryId != null) {
      queryParams['categoryId'] = categoryId.toString();
    }
    if (maxPrice != null) {
      queryParams['maxPrice'] = maxPrice.toStringAsFixed(0);
    }
    if (minRating != null) {
      queryParams['minRating'] = minRating.toStringAsFixed(1);
    }

    final uri = Uri.parse('${ApiConfig.baseUrl}/discovery/festivals')
        .replace(queryParameters: queryParams);

    final response = await _client.get(uri);
    if (response.statusCode != 200) {
      throw Exception('Failed to search festivals (${response.statusCode})');
    }

    return PagedFestivalResult.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
  }
}
