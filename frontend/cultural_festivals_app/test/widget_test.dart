import 'package:flutter_test/flutter_test.dart';
import 'package:cultural_festivals_app/main.dart';

void main() {
  testWidgets('App renders JoinMyFestival title', (WidgetTester tester) async {
    await tester.pumpWidget(const CulturalFestivalsApp());
    expect(find.text('JoinMyFestival'), findsOneWidget);
  });
}
