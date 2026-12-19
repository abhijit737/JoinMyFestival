import 'package:flutter/material.dart';

class AppTheme {
  static const Color primaryCoral = Color(0xFFE0523D);
  static const Color deepIndigo = Color(0xFF1D243B);
  static const Color warmSand = Color(0xFFFAF7F2);
  static const Color cardBorder = Color(0xFFE8E2D9);
  static const Color textMuted = Color(0xFF6B7280);
  static const Color goldAccent = Color(0xFFF59E0B);

  static ThemeData get lightTheme {
    final base = ThemeData(
      useMaterial3: true,
      colorScheme: ColorScheme.fromSeed(
        seedColor: primaryCoral,
        primary: primaryCoral,
        secondary: deepIndigo,
        surface: Colors.white,
      ),
      scaffoldBackgroundColor: warmSand,
    );

    return base.copyWith(
      appBarTheme: const AppBarTheme(
        backgroundColor: Colors.white,
        foregroundColor: deepIndigo,
        elevation: 0,
        surfaceTintColor: Colors.transparent,
      ),
      cardTheme: CardThemeData(
        color: Colors.white,
        elevation: 0,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.circular(16),
          side: const BorderSide(color: cardBorder),
        ),
      ),
      inputDecorationTheme: InputDecorationTheme(
        filled: true,
        fillColor: Colors.white,
        border: OutlineInputBorder(
          borderRadius: BorderRadius.circular(12),
          borderSide: const BorderSide(color: cardBorder),
        ),
        enabledBorder: OutlineInputBorder(
          borderRadius: BorderRadius.circular(12),
          borderSide: const BorderSide(color: cardBorder),
        ),
      ),
    );
  }
}
