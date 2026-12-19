class FestivalCategoryModel {
  final int id;
  final String name;
  final String slug;
  final String? description;
  final String? iconUrl;

  const FestivalCategoryModel({
    required this.id,
    required this.name,
    required this.slug,
    this.description,
    this.iconUrl,
  });

  factory FestivalCategoryModel.fromJson(Map<String, dynamic> json) {
    return FestivalCategoryModel(
      id: json['id'] as int,
      name: json['name'] as String,
      slug: json['slug'] as String,
      description: json['description'] as String?,
      iconUrl: json['iconUrl'] as String?,
    );
  }
}

class FestivalSummaryModel {
  final String id;
  final String name;
  final String slug;
  final String categoryName;
  final String country;
  final String city;
  final double pricePerPerson;
  final String currency;
  final String status;
  final String? primaryImageUrl;
  final double averageRating;
  final int totalReviews;
  final String? nextScheduleDate;

  const FestivalSummaryModel({
    required this.id,
    required this.name,
    required this.slug,
    required this.categoryName,
    required this.country,
    required this.city,
    required this.pricePerPerson,
    required this.currency,
    required this.status,
    this.primaryImageUrl,
    required this.averageRating,
    required this.totalReviews,
    this.nextScheduleDate,
  });

  factory FestivalSummaryModel.fromJson(Map<String, dynamic> json) {
    return FestivalSummaryModel(
      id: json['id'] as String,
      name: json['name'] as String,
      slug: json['slug'] as String,
      categoryName: json['categoryName'] as String,
      country: json['country'] as String,
      city: json['city'] as String,
      pricePerPerson: (json['pricePerPerson'] as num).toDouble(),
      currency: json['currency'] as String,
      status: json['status'] as String,
      primaryImageUrl: json['primaryImageUrl'] as String?,
      averageRating: (json['averageRating'] as num).toDouble(),
      totalReviews: json['totalReviews'] as int,
      nextScheduleDate: json['nextScheduleDate'] as String?,
    );
  }
}

class PopularDestinationModel {
  final String country;
  final String city;
  final int festivalCount;
  final String? coverImageUrl;

  const PopularDestinationModel({
    required this.country,
    required this.city,
    required this.festivalCount,
    this.coverImageUrl,
  });

  factory PopularDestinationModel.fromJson(Map<String, dynamic> json) {
    return PopularDestinationModel(
      country: json['country'] as String,
      city: json['city'] as String,
      festivalCount: json['festivalCount'] as int,
      coverImageUrl: json['coverImageUrl'] as String?,
    );
  }
}

class TopHostModel {
  final String hostId;
  final String fullName;
  final String? organizationName;
  final String country;
  final String city;
  final String? profileImageUrl;
  final double averageRating;
  final int totalReviews;

  const TopHostModel({
    required this.hostId,
    required this.fullName,
    this.organizationName,
    required this.country,
    required this.city,
    this.profileImageUrl,
    required this.averageRating,
    required this.totalReviews,
  });

  factory TopHostModel.fromJson(Map<String, dynamic> json) {
    return TopHostModel(
      hostId: json['hostId'] as String,
      fullName: json['fullName'] as String,
      organizationName: json['organizationName'] as String?,
      country: json['country'] as String,
      city: json['city'] as String,
      profileImageUrl: json['profileImageUrl'] as String?,
      averageRating: (json['averageRating'] as num).toDouble(),
      totalReviews: json['totalReviews'] as int,
    );
  }
}

class HomeDiscoveryModel {
  final List<FestivalCategoryModel> categories;
  final List<PopularDestinationModel> popularDestinations;
  final List<FestivalSummaryModel> featuredFestivals;
  final List<FestivalSummaryModel> upcomingFestivals;
  final List<TopHostModel> topHosts;

  const HomeDiscoveryModel({
    required this.categories,
    required this.popularDestinations,
    required this.featuredFestivals,
    required this.upcomingFestivals,
    required this.topHosts,
  });

  factory HomeDiscoveryModel.fromJson(Map<String, dynamic> json) {
    return HomeDiscoveryModel(
      categories: (json['categories'] as List<dynamic>)
          .map((e) => FestivalCategoryModel.fromJson(e as Map<String, dynamic>))
          .toList(),
      popularDestinations: (json['popularDestinations'] as List<dynamic>)
          .map((e) => PopularDestinationModel.fromJson(e as Map<String, dynamic>))
          .toList(),
      featuredFestivals: (json['featuredFestivals'] as List<dynamic>)
          .map((e) => FestivalSummaryModel.fromJson(e as Map<String, dynamic>))
          .toList(),
      upcomingFestivals: (json['upcomingFestivals'] as List<dynamic>)
          .map((e) => FestivalSummaryModel.fromJson(e as Map<String, dynamic>))
          .toList(),
      topHosts: (json['topHosts'] as List<dynamic>)
          .map((e) => TopHostModel.fromJson(e as Map<String, dynamic>))
          .toList(),
    );
  }
}

class PagedFestivalResult {
  final List<FestivalSummaryModel> items;
  final int pageNumber;
  final int pageSize;
  final int totalCount;

  const PagedFestivalResult({
    required this.items,
    required this.pageNumber,
    required this.pageSize,
    required this.totalCount,
  });

  factory PagedFestivalResult.fromJson(Map<String, dynamic> json) {
    return PagedFestivalResult(
      items: (json['items'] as List<dynamic>)
          .map((e) => FestivalSummaryModel.fromJson(e as Map<String, dynamic>))
          .toList(),
      pageNumber: json['pageNumber'] as int,
      pageSize: json['pageSize'] as int,
      totalCount: json['totalCount'] as int,
    );
  }
}
