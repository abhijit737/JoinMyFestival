import 'package:flutter/material.dart';
import '../../../core/theme/app_theme.dart';
import '../../auth/screens/login_screen.dart';
import '../models/discovery_models.dart';
import '../services/discovery_api_service.dart';
import '../widgets/festival_card.dart';

class HomeDiscoveryScreen extends StatefulWidget {
  const HomeDiscoveryScreen({super.key});

  @override
  State<HomeDiscoveryScreen> createState() => _HomeDiscoveryScreenState();
}

class _HomeDiscoveryScreenState extends State<HomeDiscoveryScreen> {
  final _api = DiscoveryApiService();
  final _searchController = TextEditingController();
  final _countryController = TextEditingController();

  HomeDiscoveryModel? _homeData;
  List<FestivalSummaryModel>? _searchResults;
  int? _selectedCategoryId;
  bool _isLoading = true;
  bool _isSearching = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _loadHome();
  }

  @override
  void dispose() {
    _searchController.dispose();
    _countryController.dispose();
    super.dispose();
  }

  Future<void> _loadHome() async {
    setState(() {
      _isLoading = true;
      _error = null;
    });

    try {
      final data = await _api.getHomeDiscovery();
      setState(() {
        _homeData = data;
        _isLoading = false;
      });
    } catch (e) {
      setState(() {
        _error = e.toString();
        _isLoading = false;
      });
    }
  }

  Future<void> _runSearch({int? categoryId}) async {
    setState(() {
      _selectedCategoryId = categoryId;
      _isSearching = true;
    });

    try {
      final res = await _api.searchFestivals(
        searchTerm: _searchController.text,
        country: _countryController.text,
        categoryId: _selectedCategoryId,
      );
      setState(() {
        _searchResults = res.items;
        _isSearching = false;
      });
    } catch (e) {
      setState(() => _isSearching = false);
      if (mounted) {
        ScaffoldMessenger.of(context).showSnackBar(
          SnackBar(content: Text('Search failed: $e')),
        );
      }
    }
  }

  void _clearSearch() {
    _searchController.clear();
    _countryController.clear();
    setState(() {
      _selectedCategoryId = null;
      _searchResults = null;
    });
  }

  @override
  Widget build(BuildContext context) {
    final width = MediaQuery.of(context).size.width;
    final crossAxisCount = width >= 1100 ? 4 : (width >= 750 ? 2 : 1);

    return Scaffold(
      appBar: AppBar(
        title: const Row(
          mainAxisSize: MainAxisSize.min,
          children: [
            Icon(Icons.public, color: AppTheme.primaryCoral),
            SizedBox(width: 8),
            Flexible(
              child: Text(
                'JoinMyFestival',
                overflow: TextOverflow.ellipsis,
                style: TextStyle(fontWeight: FontWeight.w800),
              ),
            ),
          ],
        ),
        actions: [
          if (width >= 600) ...[
            TextButton(onPressed: _clearSearch, child: const Text('Explore')),
            TextButton(onPressed: () {}, child: const Text('Become a Host')),
          ],
          Padding(
            padding: const EdgeInsets.only(right: 12),
            child: FilledButton(
              onPressed: () {
                Navigator.of(context).push(
                  MaterialPageRoute(builder: (_) => const LoginScreen()),
                );
              },
              style: FilledButton.styleFrom(backgroundColor: AppTheme.primaryCoral),
              child: const Text('Sign In'),
            ),
          ),
        ],
      ),
      body: CustomScrollView(
        slivers: [
          SliverToBoxAdapter(child: _buildHeroSection()),
          if (_homeData != null)
            SliverToBoxAdapter(child: _buildCategoryChips(_homeData!.categories)),
          if (_isLoading)
            const SliverFillRemaining(
              child: Center(child: CircularProgressIndicator()),
            )
          else if (_error != null)
            SliverToBoxAdapter(child: _buildApiOfflineNotice())
          else if (_searchResults != null)
            ..._buildSearchResultsSlivers(crossAxisCount)
          else if (_homeData != null) ...[
            if (_homeData!.popularDestinations.isNotEmpty)
              SliverToBoxAdapter(child: _buildDestinationsSection(_homeData!.popularDestinations)),
            SliverToBoxAdapter(child: _buildSectionTitle('Featured Cultural Experiences')),
            _buildFestivalGrid(_homeData!.featuredFestivals, crossAxisCount),
            SliverToBoxAdapter(child: _buildSectionTitle('Upcoming Festivals')),
            _buildFestivalGrid(_homeData!.upcomingFestivals, crossAxisCount),
            if (_homeData!.topHosts.isNotEmpty)
              SliverToBoxAdapter(child: _buildTopHostsSection(_homeData!.topHosts)),
          ],
          SliverToBoxAdapter(child: _buildHowItWorksSection()),
          SliverToBoxAdapter(child: _buildFooter()),
        ],
      ),
    );
  }

  Widget _buildHeroSection() {
    return Container(
      padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 44),
      decoration: const BoxDecoration(
        gradient: LinearGradient(
          colors: [AppTheme.deepIndigo, Color(0xFF2E3A59)],
          begin: Alignment.topLeft,
          end: Alignment.bottomRight,
        ),
      ),
      child: Center(
        child: ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 960),
          child: Column(
            children: [
              const Text(
                'Discover Authentic Cultural Festivals Worldwide',
                textAlign: TextAlign.center,
                style: TextStyle(
                  color: Colors.white,
                  fontSize: 32,
                  fontWeight: FontWeight.w800,
                ),
              ),
              const SizedBox(height: 12),
              const Text(
                'Connect with verified local hosts for traditional celebrations, food, music, dance, and heritage workshops.',
                textAlign: TextAlign.center,
                style: TextStyle(color: Colors.white70, fontSize: 16),
              ),
              const SizedBox(height: 28),
              Container(
                padding: const EdgeInsets.all(12),
                decoration: BoxDecoration(
                  color: Colors.white,
                  borderRadius: BorderRadius.circular(16),
                ),
                child: Wrap(
                  spacing: 10,
                  runSpacing: 10,
                  alignment: WrapAlignment.center,
                  children: [
                    SizedBox(
                      width: 280,
                      child: TextField(
                        controller: _searchController,
                        decoration: const InputDecoration(
                          hintText: 'Festival, food, dance...',
                          prefixIcon: Icon(Icons.search),
                        ),
                      ),
                    ),
                    SizedBox(
                      width: 200,
                      child: TextField(
                        controller: _countryController,
                        decoration: const InputDecoration(
                          hintText: 'Country (e.g. India, Japan)',
                          prefixIcon: Icon(Icons.public),
                        ),
                      ),
                    ),
                    SizedBox(
                      height: 52,
                      child: FilledButton.icon(
                        onPressed: _isSearching ? null : () => _runSearch(categoryId: _selectedCategoryId),
                        style: FilledButton.styleFrom(backgroundColor: AppTheme.primaryCoral),
                        icon: const Icon(Icons.search),
                        label: Text(_isSearching ? 'Searching...' : 'Search'),
                      ),
                    ),
                  ],
                ),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildCategoryChips(List<FestivalCategoryModel> categories) {
    return SizedBox(
      height: 60,
      child: ListView.separated(
        padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 10),
        scrollDirection: Axis.horizontal,
        itemCount: categories.length,
        separatorBuilder: (context, index) => const SizedBox(width: 8),
        itemBuilder: (context, index) {
          final cat = categories[index];
          final selected = _selectedCategoryId == cat.id;
          return ChoiceChip(
            label: Text(cat.name),
            selected: selected,
            onSelected: (_) => _runSearch(categoryId: selected ? null : cat.id),
          );
        },
      ),
    );
  }

  List<Widget> _buildSearchResultsSlivers(int crossAxisCount) {
    return [
      SliverToBoxAdapter(
        child: Padding(
          padding: const EdgeInsets.fromLTRB(24, 16, 24, 8),
          child: Row(
            mainAxisAlignment: MainAxisAlignment.spaceBetween,
            children: [
              Text(
                'Search Results (${_searchResults!.length})',
                style: const TextStyle(fontSize: 20, fontWeight: FontWeight.w700, color: AppTheme.deepIndigo),
              ),
              TextButton(onPressed: _clearSearch, child: const Text('Clear Filters')),
            ],
          ),
        ),
      ),
      _buildFestivalGrid(_searchResults!, crossAxisCount),
    ];
  }

  Widget _buildSectionTitle(String title) {
    return Padding(
      padding: const EdgeInsets.fromLTRB(24, 28, 24, 12),
      child: Text(
        title,
        style: const TextStyle(fontSize: 22, fontWeight: FontWeight.w800, color: AppTheme.deepIndigo),
      ),
    );
  }

  Widget _buildFestivalGrid(List<FestivalSummaryModel> items, int crossAxisCount) {
    if (items.isEmpty) {
      return const SliverToBoxAdapter(
        child: Padding(
          padding: EdgeInsets.all(24),
          child: Text('No cultural experiences found matching your criteria.'),
        ),
      );
    }

    return SliverPadding(
      padding: const EdgeInsets.symmetric(horizontal: 24),
      sliver: SliverGrid(
        gridDelegate: SliverGridDelegateWithFixedCrossAxisCount(
          crossAxisCount: crossAxisCount,
          crossAxisSpacing: 16,
          mainAxisSpacing: 16,
          childAspectRatio: 0.92,
        ),
        delegate: SliverChildBuilderDelegate(
          (context, index) => FestivalCard(festival: items[index], onTap: () {}),
          childCount: items.length,
        ),
      ),
    );
  }

  Widget _buildDestinationsSection(List<PopularDestinationModel> destinations) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        _buildSectionTitle('Popular Destinations'),
        SizedBox(
          height: 110,
          child: ListView.separated(
            padding: const EdgeInsets.symmetric(horizontal: 24),
            scrollDirection: Axis.horizontal,
            itemCount: destinations.length,
            separatorBuilder: (context, index) => const SizedBox(width: 12),
            itemBuilder: (context, index) {
              final d = destinations[index];
              return ActionChip(
                avatar: const Icon(Icons.location_city, color: AppTheme.primaryCoral),
                label: Text('${d.city}, ${d.country} (${d.festivalCount})'),
                onPressed: () {
                  _countryController.text = d.country;
                  _runSearch(categoryId: _selectedCategoryId);
                },
              );
            },
          ),
        ),
      ],
    );
  }

  Widget _buildTopHostsSection(List<TopHostModel> hosts) {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        _buildSectionTitle('Top-Rated Cultural Hosts'),
        SizedBox(
          height: 130,
          child: ListView.separated(
            padding: const EdgeInsets.symmetric(horizontal: 24),
            scrollDirection: Axis.horizontal,
            itemCount: hosts.length,
            separatorBuilder: (context, index) => const SizedBox(width: 12),
            itemBuilder: (context, index) {
              final h = hosts[index];
              return SizedBox(
                width: 240,
                child: Card(
                  child: Padding(
                    padding: const EdgeInsets.all(14),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      mainAxisAlignment: MainAxisAlignment.center,
                      children: [
                        Text(h.organizationName ?? h.fullName,
                            maxLines: 1,
                            overflow: TextOverflow.ellipsis,
                            style: const TextStyle(fontWeight: FontWeight.w700)),
                        Text('${h.city}, ${h.country}', style: const TextStyle(color: AppTheme.textMuted, fontSize: 12)),
                        const SizedBox(height: 8),
                        Row(
                          children: [
                            const Icon(Icons.star, size: 16, color: AppTheme.goldAccent),
                            const SizedBox(width: 4),
                            Text('${h.averageRating.toStringAsFixed(1)} (${h.totalReviews} reviews)'),
                          ],
                        ),
                      ],
                    ),
                  ),
                ),
              );
            },
          ),
        ),
      ],
    );
  }

  Widget _buildApiOfflineNotice() {
    return Padding(
      padding: const EdgeInsets.all(24),
      child: Card(
        child: Padding(
          padding: const EdgeInsets.all(20),
          child: Column(
            children: [
              const Icon(Icons.cloud_off, size: 40, color: AppTheme.primaryCoral),
              const SizedBox(height: 10),
              const Text(
                'Connect to the CulturalFestivals API to load live festivals.',
                style: TextStyle(fontWeight: FontWeight.w700, fontSize: 16),
              ),
              const SizedBox(height: 6),
              Text(_error ?? '', style: const TextStyle(color: AppTheme.textMuted, fontSize: 12)),
              const SizedBox(height: 12),
              OutlinedButton.icon(
                onPressed: _loadHome,
                icon: const Icon(Icons.refresh),
                label: const Text('Retry'),
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildHowItWorksSection() {
    return Padding(
      padding: const EdgeInsets.fromLTRB(24, 40, 24, 24),
      child: Card(
        child: Padding(
          padding: const EdgeInsets.all(24),
          child: Column(
            children: [
              const Text('How It Works', style: TextStyle(fontSize: 22, fontWeight: FontWeight.w800)),
              const SizedBox(height: 16),
              Wrap(
                spacing: 24,
                runSpacing: 16,
                alignment: WrapAlignment.spaceEvenly,
                children: const [
                  _StepTile(icon: Icons.explore, title: '1. Discover', subtitle: 'Filter authentic festivals by country, category & dates.'),
                  _StepTile(icon: Icons.lock_outline, title: '2. Book & Pay', subtitle: 'Pay securely in your currency via Stripe or Razorpay.'),
                  _StepTile(icon: Icons.qr_code_2, title: '3. Experience', subtitle: 'Show your instant QR ticket and enjoy local traditions.'),
                ],
              ),
            ],
          ),
        ),
      ),
    );
  }

  Widget _buildFooter() {
    return Container(
      color: AppTheme.deepIndigo,
      padding: const EdgeInsets.symmetric(horizontal: 24, vertical: 28),
      child: const Text(
        '© 2026 JoinMyFestival — Global Cultural Festival & Experience Platform • Privacy • Terms • Cancellation Policy',
        textAlign: TextAlign.center,
        style: TextStyle(color: Colors.white70, fontSize: 12),
      ),
    );
  }
}

class _StepTile extends StatelessWidget {
  final IconData icon;
  final String title;
  final String subtitle;

  const _StepTile({required this.icon, required this.title, required this.subtitle});

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: 240,
      child: Column(
        children: [
          Icon(icon, size: 36, color: AppTheme.primaryCoral),
          const SizedBox(height: 8),
          Text(title, style: const TextStyle(fontWeight: FontWeight.w700, fontSize: 16)),
          const SizedBox(height: 4),
          Text(subtitle, textAlign: TextAlign.center, style: const TextStyle(color: AppTheme.textMuted, fontSize: 13)),
        ],
      ),
    );
  }
}
