import 'package:flutter/material.dart';
import 'core/theme/app_theme.dart';
import 'features/discovery/screens/home_discovery_screen.dart';

void main() {
  runApp(const CulturalFestivalsApp());
}

class CulturalFestivalsApp extends StatelessWidget {
  const CulturalFestivalsApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      title: 'JoinMyFestival — Global Cultural Festivals',
      debugShowCheckedModeBanner: false,
      theme: AppTheme.lightTheme,
      home: const HomeDiscoveryScreen(),
    );
  }
}
