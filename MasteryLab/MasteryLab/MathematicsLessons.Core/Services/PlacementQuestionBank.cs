namespace MathematicsLessons.Core.Services;

/// Placement bank: grade-appropriate items. ImagePath is relative to wwwroot (local files).
public static class PlacementQuestionBank
{
    public sealed record Item(int Index, int GradeBand, string Prompt, string[] Options, int CorrectIndex, string? ImagePath = null);

    public static IReadOnlyList<Item> All { get; } = Build();

    private static IReadOnlyList<Item> Build()
    {
        var list = new List<Item>(238);
        list.Add(new Item(0, 1, "Колко е 2 + 3?", new[] { "5", "6", "4", "2" }, 0));
        list.Add(new Item(1, 1, "Колко е 5 + 1?", new[] { "6", "7", "5", "—3" }, 0));
        list.Add(new Item(2, 1, "Колко е 4 + 4?", new[] { "9", "7", "4", "8" }, 3));
        list.Add(new Item(3, 1, "Колко е 1 + 8?", new[] { "9", "10", "8", "1" }, 0));
        list.Add(new Item(4, 1, "Колко е 3 + 6?", new[] { "10", "8", "3", "9" }, 3));
        list.Add(new Item(5, 1, "Колко е 7 + 2?", new[] { "8", "7", "9", "10" }, 2));
        list.Add(new Item(6, 1, "Колко е 6 + 3?", new[] { "6", "9", "10", "8" }, 1));
        list.Add(new Item(7, 1, "Колко е 0 + 5?", new[] { "0", "5", "6", "4" }, 1));
        list.Add(new Item(8, 1, "Колко е 9 + 1?", new[] { "11", "9", "—3", "10" }, 3));
        list.Add(new Item(9, 1, "Колко е 8 + 2?", new[] { "11", "9", "8", "10" }, 3));
        list.Add(new Item(10, 1, "Колко е 7 − 2?", new[] { "9", "4", "5", "6" }, 2));
        list.Add(new Item(11, 1, "Колко е 9 − 5?", new[] { "5", "14", "3", "4" }, 3));
        list.Add(new Item(12, 1, "Колко е 10 − 1?", new[] { "8", "9", "10", "11" }, 1));
        list.Add(new Item(13, 1, "Колко е 6 − 6?", new[] { "0", "1", "12", "—3" }, 0));
        list.Add(new Item(14, 1, "Колко е 8 − 3?", new[] { "11", "4", "5", "6" }, 2));
        list.Add(new Item(15, 1, "Колко е 5 − 4?", new[] { "2", "9", "0", "1" }, 3));
        list.Add(new Item(16, 1, "Колко страни има триъгълникът?", new[] { "4", "5", "2", "3" }, 3, "images/placement/triangle-angles.svg"));
        list.Add(new Item(17, 1, "Колко върха има квадратът?", new[] { "5", "6", "4", "3" }, 2, "images/placement/square.svg"));
        list.Add(new Item(18, 1, "Кое е по-голямо: 9 или 6?", new[] { "6", "3", "0", "9" }, 3));
        list.Add(new Item(19, 2, "Колко е 12 + 15?", new[] { "37", "22", "28", "27" }, 3));
        list.Add(new Item(20, 2, "Колко е 40 + 18?", new[] { "58", "68", "22", "59" }, 0));
        list.Add(new Item(21, 2, "Колко е 20 + 30?", new[] { "60", "45", "51", "50" }, 3));
        list.Add(new Item(22, 2, "Колко е 18 + 7?", new[] { "26", "25", "35", "11" }, 1));
        list.Add(new Item(23, 2, "Колко е 50 + 25?", new[] { "76", "75", "85", "25" }, 1));
        list.Add(new Item(24, 2, "Колко е 7 × 2?", new[] { "13", "14", "21", "9" }, 1));
        list.Add(new Item(25, 2, "Колко е 5 × 5?", new[] { "10", "24", "25", "30" }, 2));
        list.Add(new Item(26, 2, "Колко е 9 × 3?", new[] { "12", "26", "27", "36" }, 2));
        list.Add(new Item(27, 2, "Колко е 6 × 4?", new[] { "30", "10", "23", "24" }, 3));
        list.Add(new Item(28, 2, "Колко е 8 × 5?", new[] { "40", "48", "13", "39" }, 0));
        list.Add(new Item(29, 2, "Периметър на квадрат със страна 5?", new[] { "25", "15", "20", "10" }, 2, "images/placement/square.svg"));
        list.Add(new Item(30, 2, "Правоъгълник 10×6 — периметър?", new[] { "16", "60", "24", "32" }, 3, "images/placement/rectangle.svg"));
        list.Add(new Item(31, 3, "Колко е 8 × 7?", new[] { "48", "56", "63", "15" }, 1));
        list.Add(new Item(32, 3, "Колко е 9 × 9?", new[] { "81", "90", "18", "72" }, 0));
        list.Add(new Item(33, 3, "Колко е 15 × 3?", new[] { "18", "30", "45", "48" }, 2));
        list.Add(new Item(34, 3, "Колко е 4 × 12?", new[] { "44", "48", "60", "16" }, 1));
        list.Add(new Item(35, 3, "Колко е 72 : 8?", new[] { "10", "8", "—3", "9" }, 3));
        list.Add(new Item(36, 3, "Колко е 36 : 6?", new[] { "5", "—3", "6", "7" }, 2));
        list.Add(new Item(37, 3, "Колко е 63 : 7?", new[] { "7", "8", "9", "10" }, 2));
        list.Add(new Item(38, 3, "Колко е 1000 : 8?", new[] { "126", "8", "124", "125" }, 3));
        list.Add(new Item(39, 3, "Лице на правоъгълник 4×6?", new[] { "48", "24", "10", "20" }, 1, "images/placement/rectangle.svg"));
        list.Add(new Item(40, 3, "Лице на квадрат със страна 6?", new[] { "24", "12", "30", "36" }, 3, "images/placement/square.svg"));
        list.Add(new Item(41, 4, "1/2 + 1/2 = ?", new[] { "1", "1/4", "2", "0" }, 0));
        list.Add(new Item(42, 4, "25% от 100 = ?", new[] { "20", "50", "75", "25" }, 3));
        list.Add(new Item(43, 4, "3/4 от 20 = ?", new[] { "5", "10", "12", "15" }, 3));
        list.Add(new Item(44, 4, "0,25 = ?", new[] { "1/4", "1/2", "1/5", "2/5" }, 0));
        list.Add(new Item(45, 4, "Периметър на квадрат със страна 7?", new[] { "49", "14", "21", "28" }, 3, "images/placement/square.svg"));
        list.Add(new Item(46, 4, "Лице на квадрат със страна 7?", new[] { "35", "49", "28", "14" }, 1, "images/placement/square.svg"));
        list.Add(new Item(47, 4, "Кола минава 60 km за 2 h. Средна скорост?", new[] { "20 km/h", "30 km/h", "60 km/h", "120 km/h" }, 1));
        list.Add(new Item(48, 4, "Път = 5 km, време = 1 h. Скорост?", new[] { "10 km/h", "5 km/h", "6 km/h", "4 km/h" }, 1));
        list.Add(new Item(49, 4, "Скорост 40 km/h, време 3 h. Път?", new[] { "100 km", "120 km", "40 km", "80 km" }, 1));
        list.Add(new Item(50, 4, "Правоъгълник 10×6 — лице?", new[] { "60", "32", "16", "48" }, 0, "images/placement/rectangle.svg"));
        list.Add(new Item(51, 4, "Периметър на квадрат със страна 2?", new[] { "8", "4", "12", "—3" }, 0));
        list.Add(new Item(52, 4, "Периметър на квадрат със страна 3?", new[] { "6", "16", "12", "9" }, 2));
        list.Add(new Item(53, 4, "Периметър на квадрат със страна 4?", new[] { "8", "20", "—3", "16" }, 3));
        list.Add(new Item(54, 4, "Периметър на квадрат със страна 5?", new[] { "20", "25", "10", "24" }, 0));
        list.Add(new Item(55, 4, "Периметър на квадрат със страна 6?", new[] { "24", "36", "12", "28" }, 0));
        list.Add(new Item(56, 4, "Периметър на квадрат със страна 7?", new[] { "49", "14", "32", "28" }, 3));
        list.Add(new Item(57, 4, "Периметър на квадрат със страна 8?", new[] { "64", "16", "36", "32" }, 3));
        list.Add(new Item(58, 4, "Периметър на квадрат със страна 9?", new[] { "18", "40", "36", "81" }, 2));
        list.Add(new Item(59, 4, "Периметър на квадрат със страна 10?", new[] { "40", "100", "20", "44" }, 0));
        list.Add(new Item(60, 4, "Периметър на квадрат със страна 11?", new[] { "121", "22", "48", "44" }, 3));
        list.Add(new Item(61, 4, "Периметър на квадрат със страна 12?", new[] { "52", "48", "144", "24" }, 1));
        list.Add(new Item(62, 4, "Периметър на квадрат със страна 13?", new[] { "169", "26", "56", "52" }, 3));
        list.Add(new Item(63, 4, "Периметър на квадрат със страна 14?", new[] { "56", "196", "28", "60" }, 0));
        list.Add(new Item(64, 5, "НОД на 12 и 18?", new[] { "9", "6", "2", "3" }, 1));
        list.Add(new Item(65, 5, "НОК на 4 и 6?", new[] { "12", "24", "8", "10" }, 0));
        list.Add(new Item(66, 5, "15% от 200 = ?", new[] { "30", "20", "15", "40" }, 0));
        list.Add(new Item(67, 5, "Просто число е:", new[] { "9", "15", "21", "17" }, 3));
        list.Add(new Item(68, 5, "Сума на ъглите в триъгълник?", new[] { "90°", "360°", "270°", "180°" }, 3, "images/placement/triangle-angles.svg"));
        list.Add(new Item(69, 5, "Ъгъл 90° се нарича:", new[] { "остър", "тъп", "изпънат", "прав" }, 3));
        list.Add(new Item(70, 5, "1 km = ? m", new[] { "10000", "1000", "100", "10" }, 1));
        list.Add(new Item(71, 5, "В равнобедрен триъгълник двата ъгъла при основата са по 70°. Третият?", new[] { "40°", "70°", "110°", "30°" }, 0, "images/placement/triangle-angles.svg"));
        list.Add(new Item(72, 5, "Пешеходец: 4 km/h, 2,5 h. Път?", new[] { "10 km", "6,5 km", "8 km", "12 km" }, 0));
        list.Add(new Item(73, 5, "Влак: 90 km/h, път 180 km. Време?", new[] { "2 h", "1 h", "3 h", "1,5 h" }, 0));
        list.Add(new Item(74, 5, "НОД(12,18)?", new[] { "7", "12", "18", "6" }, 3));
        list.Add(new Item(75, 5, "НОД(15,25)?", new[] { "25", "5", "6", "15" }, 1));
        list.Add(new Item(76, 5, "НОД(8,12)?", new[] { "12", "4", "5", "8" }, 1));
        list.Add(new Item(77, 5, "НОД(9,15)?", new[] { "15", "3", "4", "9" }, 1));
        list.Add(new Item(78, 5, "НОД(14,21)?", new[] { "21", "7", "8", "14" }, 1));
        list.Add(new Item(79, 5, "10% от 80 = ?", new[] { "40", "13", "8", "10" }, 2));
        list.Add(new Item(80, 5, "20% от 80 = ?", new[] { "16", "20", "40", "21" }, 0));
        list.Add(new Item(81, 5, "25% от 80 = ?", new[] { "40", "—3", "20", "25" }, 2));
        list.Add(new Item(82, 5, "50% от 80 = ?", new[] { "45", "—3", "40", "50" }, 2));
        list.Add(new Item(83, 6, "−3 + 5 = ?", new[] { "-2", "8", "-8", "2" }, 3));
        list.Add(new Item(84, 6, "−4 × 3 = ?", new[] { "7", "-12", "12", "-7" }, 1));
        list.Add(new Item(85, 6, "|−7| = ?", new[] { "14", "7", "-7", "0" }, 1));
        list.Add(new Item(86, 6, "Ако a = 3, то 2a + 1 = ?", new[] { "7", "5", "6", "8" }, 0));
        list.Add(new Item(87, 6, "Питагор: катети 3 и 4. Хипотенуза?", new[] { "5", "6", "7", "12" }, 0, "images/placement/triangle-3-4-5.svg"));
        list.Add(new Item(88, 6, "Питагор: катети 6 и 8. Хипотенуза?", new[] { "10", "14", "7", "12" }, 0, "images/placement/triangle-3-4-5.svg"));
        list.Add(new Item(89, 6, "Лице на успоредник: основа 6, височина 4?", new[] { "12", "20", "24", "10" }, 2));
        list.Add(new Item(90, 6, "Скорост 15 m/s в km/h? (приблизително ×3,6)", new[] { "30", "60", "54", "15" }, 2));
        list.Add(new Item(91, 6, "От А до Б 120 km, 2 h. Средна скорост?", new[] { "80 km/h", "60 km/h", "120 km/h", "40 km/h" }, 1));
        list.Add(new Item(92, 6, "|(-8)| = ?", new[] { "8", "-8", "9", "0" }, 0));
        list.Add(new Item(93, 6, "|(-7)| = ?", new[] { "8", "0", "7", "-7" }, 2));
        list.Add(new Item(94, 6, "|(-6)| = ?", new[] { "-6", "7", "0", "6" }, 3));
        list.Add(new Item(95, 6, "|(-5)| = ?", new[] { "5", "-5", "6", "0" }, 0));
        list.Add(new Item(96, 6, "|(-4)| = ?", new[] { "0", "4", "-4", "5" }, 1));
        list.Add(new Item(97, 6, "|(-3)| = ?", new[] { "0", "3", "-3", "4" }, 1));
        list.Add(new Item(98, 6, "|(-2)| = ?", new[] { "0", "2", "-2", "3" }, 1));
        list.Add(new Item(99, 6, "|(-1)| = ?", new[] { "1", "-1", "2", "0" }, 0));
        list.Add(new Item(100, 6, "|1| = ?", new[] { "2", "0", "1", "-1" }, 2));
        list.Add(new Item(101, 6, "|2| = ?", new[] { "3", "0", "2", "-2" }, 2));
        list.Add(new Item(102, 6, "|3| = ?", new[] { "3", "-3", "4", "0" }, 0));
        list.Add(new Item(103, 6, "|4| = ?", new[] { "-4", "5", "0", "4" }, 3));
        list.Add(new Item(104, 6, "|5| = ?", new[] { "0", "5", "-5", "6" }, 1));
        list.Add(new Item(105, 6, "|6| = ?", new[] { "7", "0", "6", "-6" }, 2));
        list.Add(new Item(106, 6, "|7| = ?", new[] { "8", "0", "7", "-7" }, 2));
        list.Add(new Item(107, 6, "|8| = ?", new[] { "8", "-8", "9", "0" }, 0));
        list.Add(new Item(108, 7, "2x + 4 = 10. x = ?", new[] { "5", "3", "2", "4" }, 1));
        list.Add(new Item(109, 7, "x − 7 = 2. x = ?", new[] { "14", "9", "5", "-5" }, 1));
        list.Add(new Item(110, 7, "3(x + 1) = 12. x = ?", new[] { "2", "4", "5", "3" }, 3));
        list.Add(new Item(111, 7, "5⁰ = ?", new[] { "1", "0", "5", "25" }, 0));
        list.Add(new Item(112, 7, "√81 = ?", new[] { "40", "9", "8", "10" }, 1));
        list.Add(new Item(113, 7, "2³ = ?", new[] { "4", "8", "6", "9" }, 1));
        list.Add(new Item(114, 7, "Кръг с r = 5. Диаметър?", new[] { "25", "15", "10", "5" }, 2, "images/placement/circle-r.svg"));
        list.Add(new Item(115, 7, "Лице на кръг r=5 (π≈3,14): приблизително?", new[] { "78,5", "31,4", "25", "15,7" }, 0, "images/placement/circle-r.svg"));
        list.Add(new Item(116, 7, "Мотоциклет: 80 km/h, 45 min. Път?", new[] { "80 km", "40 km", "100 km", "60 km" }, 3));
        list.Add(new Item(117, 7, "Ъгъл при успоредни прави (съответни) = 65°. Другият?", new[] { "65°", "115°", "25°", "90°" }, 0, "images/placement/parallel-angles.svg"));
        list.Add(new Item(118, 7, "2x = 4. x = ?", new[] { "4", "2", "3", "1" }, 1));
        list.Add(new Item(119, 7, "2x = 6. x = ?", new[] { "2", "6", "3", "4" }, 2));
        list.Add(new Item(120, 7, "2x = 8. x = ?", new[] { "8", "4", "5", "3" }, 1));
        list.Add(new Item(121, 7, "2x = 10. x = ?", new[] { "10", "5", "6", "4" }, 1));
        list.Add(new Item(122, 7, "2x = 12. x = ?", new[] { "5", "12", "6", "7" }, 2));
        list.Add(new Item(123, 7, "2x = 14. x = ?", new[] { "14", "7", "8", "6" }, 1));
        list.Add(new Item(124, 7, "2x = 16. x = ?", new[] { "9", "7", "16", "8" }, 3));
        list.Add(new Item(125, 7, "2x = 18. x = ?", new[] { "10", "8", "18", "9" }, 3));
        list.Add(new Item(126, 7, "2x = 20. x = ?", new[] { "20", "10", "11", "9" }, 1));
        list.Add(new Item(127, 7, "2x = 22. x = ?", new[] { "12", "10", "22", "11" }, 3));
        list.Add(new Item(128, 7, "2x = 24. x = ?", new[] { "13", "11", "24", "12" }, 3));
        list.Add(new Item(129, 7, "2x = 26. x = ?", new[] { "26", "13", "14", "12" }, 1));
        list.Add(new Item(130, 7, "2x = 28. x = ?", new[] { "13", "28", "14", "15" }, 2));
        list.Add(new Item(131, 7, "2x = 30. x = ?", new[] { "30", "15", "16", "14" }, 1));
        list.Add(new Item(132, 8, "(x+2)(x+3) = ?", new[] { "x²+5x+6", "x²+6x+5", "x²+5", "x²+6" }, 0));
        list.Add(new Item(133, 8, "x² − 9 = ?", new[] { "x(x−9)", "(x−3)(x+3)", "(x−9)(x+1)", "(x−3)²" }, 1));
        list.Add(new Item(134, 8, "Наклон на y = 2x + 1?", new[] { "0", "-1", "2", "1" }, 2));
        list.Add(new Item(135, 8, "Питагор: 5 и 12. Хипотенуза?", new[] { "7", "10", "13", "17" }, 2, "images/placement/triangle-3-4-5.svg"));
        list.Add(new Item(136, 8, "sin 30° = ?", new[] { "√3/2", "1/2", "1", "√2/2" }, 1));
        list.Add(new Item(137, 8, "cos 60° = ?", new[] { "1/2", "1", "0", "√3/2" }, 0));
        list.Add(new Item(138, 8, "tan 45° = ?", new[] { "1/2", "1", "0", "√3" }, 1));
        list.Add(new Item(139, 8, "Дискриминанта на ax²+bx+c?", new[] { "b²−4ac", "b²+4ac", "2ab", "a²−4bc" }, 0));
        list.Add(new Item(140, 8, "Куб с ръб 4. Обем?", new[] { "48", "32", "64", "16" }, 2, "images/placement/cube.svg"));
        list.Add(new Item(141, 8, "Куб с ръб 4. Лице на повърхнина?", new[] { "64", "48", "24", "96" }, 3, "images/placement/cube.svg"));
        list.Add(new Item(142, 8, "Точка (3, 4). Разстояние до (0,0)?", new[] { "5", "7", "3", "4" }, 0, "images/placement/coords.svg"));
        list.Add(new Item(143, 8, "Автомобил: 90 km за 1,5 h. Скорост?", new[] { "45 km/h", "135 km/h", "60 km/h", "90 km/h" }, 2));
        list.Add(new Item(144, 8, "√4 = ?", new[] { "—3", "2", "3", "4" }, 1));
        list.Add(new Item(145, 8, "√9 = ?", new[] { "4", "6", "9", "3" }, 3));
        list.Add(new Item(146, 8, "√16 = ?", new[] { "16", "4", "5", "8" }, 1));
        list.Add(new Item(147, 8, "√25 = ?", new[] { "6", "10", "25", "5" }, 3));
        list.Add(new Item(148, 8, "√36 = ?", new[] { "6", "7", "12", "36" }, 0));
        list.Add(new Item(149, 8, "√49 = ?", new[] { "14", "49", "7", "8" }, 2));
        list.Add(new Item(150, 8, "√64 = ?", new[] { "9", "16", "64", "8" }, 3));
        list.Add(new Item(151, 8, "√81 = ?", new[] { "10", "18", "81", "9" }, 3));
        list.Add(new Item(152, 8, "√100 = ?", new[] { "100", "10", "11", "20" }, 1));
        list.Add(new Item(153, 8, "√121 = ?", new[] { "22", "121", "11", "12" }, 2));
        list.Add(new Item(154, 9, "x² − 5x + 6 = 0. Корени?", new[] { "−2 и −3", "0 и 5", "2 и 3", "1 и 6" }, 2));
        list.Add(new Item(155, 9, "log₁₀(100) = ?", new[] { "2", "1", "10", "100" }, 0));
        list.Add(new Item(156, 9, "10³ = ?", new[] { "30", "100", "10000", "1000" }, 3));
        list.Add(new Item(157, 9, "sin²α + cos²α = ?", new[] { "1", "0", "2", "sin 2α" }, 0));
        list.Add(new Item(158, 9, "Сума 1+2+…+n = ?", new[] { "n/2", "2n", "n(n+1)/2", "n²" }, 2));
        list.Add(new Item(159, 9, "Трапец основи 8 и 14, h=5. Лице?", new[] { "40", "70", "35", "55" }, 3, "images/placement/trapezoid.svg"));
        list.Add(new Item(160, 9, "sin 90° = ?", new[] { "1/2", "√2/2", "1", "0" }, 2));
        list.Add(new Item(161, 9, "cos 0° = ?", new[] { "1/2", "-1", "1", "0" }, 2));
        list.Add(new Item(162, 9, "Обем на правоъгълен паралелепипед 2×3×4?", new[] { "18", "12", "24", "9" }, 2, "images/placement/cube.svg"));
        list.Add(new Item(163, 9, "Кораб: 24 km, 40 min. Скорост в km/h?", new[] { "24", "40", "30", "36" }, 3));
        list.Add(new Item(164, 9, "log₁₀(10^2) = ?", new[] { "20", "1", "2", "10" }, 2));
        list.Add(new Item(165, 9, "log₁₀(10^3) = ?", new[] { "1", "3", "10", "30" }, 1));
        list.Add(new Item(166, 9, "log₁₀(10^4) = ?", new[] { "10", "40", "1", "4" }, 3));
        list.Add(new Item(167, 9, "log₁₀(10^5) = ?", new[] { "50", "1", "5", "10" }, 2));
        list.Add(new Item(168, 9, "Аритм. прогресия: 3, 7, 11… d=?", new[] { "3", "5", "7", "4" }, 3));
        list.Add(new Item(169, 9, "Аритм. прогресия: 5, 7, 9… d=?", new[] { "3", "7", "2", "5" }, 2));
        list.Add(new Item(170, 9, "Аритм. прогресия: 7, 10, 13… d=?", new[] { "7", "4", "10", "3" }, 3));
        list.Add(new Item(171, 10, "Производна на x³?", new[] { "x²", "3x", "x³/3", "3x²" }, 3));
        list.Add(new Item(172, 10, "∫ 2x dx (без C)?", new[] { "x", "2", "x²", "2x²" }, 2));
        list.Add(new Item(173, 10, "lim x→0 (sin x)/x = ?", new[] { "0", "∞", "няма", "1" }, 3));
        list.Add(new Item(174, 10, "e⁰ = ?", new[] { "0", "e", "-1", "1" }, 3));
        list.Add(new Item(175, 10, "ln(e) = ?", new[] { "1", "0", "e", "10" }, 0));
        list.Add(new Item(176, 10, "i² = ?", new[] { "0", "-1", "1", "i" }, 1));
        list.Add(new Item(177, 10, "Вероятност ези при монета?", new[] { "2", "1/2", "0", "1" }, 1));
        list.Add(new Item(178, 10, "sin 0° = ?", new[] { "1/2", "-1", "0", "1" }, 2));
        list.Add(new Item(179, 10, "Сфера: формулата за обем включва:", new[] { "4 π r²", "π r² h", "2 π r", "4/3 π r³" }, 3));
        list.Add(new Item(180, 10, "Самолет: 800 km, 2 h 40 min. Средна скорост?", new[] { "200 km/h", "320 km/h", "300 km/h", "400 km/h" }, 2));
        list.Add(new Item(181, 10, "Производна на x^2: коефициент пред x^1?", new[] { "3", "—3", "2", "1" }, 2));
        list.Add(new Item(182, 10, "Производна на x^3: коефициент пред x^2?", new[] { "3", "2", "4", "1" }, 0));
        list.Add(new Item(183, 10, "Производна на x^4: коефициент пред x^3?", new[] { "5", "1", "4", "3" }, 2));
        list.Add(new Item(184, 10, "Производна на x^5: коефициент пред x^4?", new[] { "5", "4", "6", "1" }, 0));
        list.Add(new Item(185, 10, "Производна на x^6: коефициент пред x^5?", new[] { "7", "1", "6", "5" }, 2));
        list.Add(new Item(186, 10, "Производна на x^7: коефициент пред x^6?", new[] { "8", "1", "7", "6" }, 2));
        list.Add(new Item(187, 10, "Производна на x^8: коефициент пред x^7?", new[] { "8", "7", "9", "1" }, 0));
        list.Add(new Item(188, 11, "Производна на sin x?", new[] { "−cos x", "sin x", "−sin x", "cos x" }, 3));
        list.Add(new Item(189, 11, "Производна на e^x?", new[] { "ln x", "e^x", "x e^{x−1}", "1/e^x" }, 1));
        list.Add(new Item(190, 11, "∫ 1/x dx = ?", new[] { "x + C", "1/x² + C", "e^x + C", "ln|x| + C" }, 3));
        list.Add(new Item(191, 11, "a_n = 1/n → граница?", new[] { "∞", "няма", "0", "1" }, 2));
        list.Add(new Item(192, 11, "P(A|B) = ?", new[] { "P(A)P(B)", "P(B|A)", "P(A∩B)/P(B)", "P(A)+P(B)" }, 2));
        list.Add(new Item(193, 11, "u·v = 0 означава:", new[] { "перпендикулярни", "успоредни", "равни", "нулеви" }, 0));
        list.Add(new Item(194, 11, "lim (1+1/n)^n = ?", new[] { "∞", "e", "1", "0" }, 1));
        list.Add(new Item(195, 11, "Втора производна показва:", new[] { "интеграл", "модул", "изпъкналост/вдлъбнатост", "само нули" }, 2));
        list.Add(new Item(196, 11, "tan 30° = ?", new[] { "0", "1/√3", "√3", "1" }, 1));
        list.Add(new Item(197, 11, "Конус: V = (1/3)π r² h. При r=3, h=4 (π≈3): приблизително?", new[] { "9", "12", "36", "18" }, 1));
        list.Add(new Item(198, 12, "Производна на ln x?", new[] { "1/x", "x", "e^x", "1/x²" }, 0));
        list.Add(new Item(199, 12, "∫ cos x dx = ?", new[] { "sin x + C", "−sin x + C", "cos x + C", "−cos x + C" }, 0));
        list.Add(new Item(200, 12, "Σ 1/n² е:", new[] { "неопределен", "сходящ", "разходящ", "осцилиращ" }, 1));
        list.Add(new Item(201, 12, "Σ 1/n е:", new[] { "нулев", "разходящ", "сходящ", "геометричен" }, 1));
        list.Add(new Item(202, 12, "|a+bi| = ?", new[] { "a+b", "a−b", "ab", "√(a²+b²)" }, 3));
        list.Add(new Item(203, 12, "AB = BA винаги?", new[] { "не", "да", "не е дефинирано", "само 1×1" }, 0));
        list.Add(new Item(204, 12, "Градиент сочи към:", new[] { "намаляване", "нула", "тангента", "най-стръмно нарастване" }, 3));
        list.Add(new Item(205, 12, "∫ от −1 до 1 на x dx?", new[] { "0", "1", "-1", "2" }, 0));
        list.Add(new Item(206, 12, "cos 90° = ?", new[] { "1/2", "-1", "0", "1" }, 2));
        list.Add(new Item(207, 12, "Цилиндър: V = π r² h. r=2, h=5 (π≈3,14): приблизително?", new[] { "31,4", "20", "50", "62,8" }, 3));
        list.Add(new Item(208, 13, "lim x→∞ (3x²+1)/(x²+5) = ?", new[] { "0", "1", "∞", "3" }, 3));
        list.Add(new Item(209, 13, "Производна на x^n?", new[] { "x^{n−1}", "n x^{n−1}", "x^n", "n x^n" }, 1));
        list.Add(new Item(210, 13, "∫ x^n dx (n≠−1)?", new[] { "ln x", "x^{n+1}/(n+1)+C", "n x^{n−1}", "x^n/n" }, 1));
        list.Add(new Item(211, 13, "Производна на константа?", new[] { "x", "const", "0", "1" }, 2));
        list.Add(new Item(212, 13, "Правило на Лопитал при:", new[] { "произведения", "0/0 или ∞/∞", "само 0/0", "суми" }, 1));
        list.Add(new Item(213, 13, "df = ?", new[] { "f'(x) dx", "f(x) dx", "∫f", "f''" }, 0));
        list.Add(new Item(214, 13, "Теорема на Рол изисква f(a)=f(b) и:", new[] { "непрекъснатост и диференцируемост", "само непрекъснатост", "интегруемост", "нищо" }, 0));
        list.Add(new Item(215, 13, "∫_1^∞ 1/x² dx:", new[] { "0", "∞", "сходящ", "разходящ" }, 2));
        list.Add(new Item(216, 13, "Средна стойност на f на [a,b]:", new[] { "(1/(b−a))∫f", "f((a+b)/2)", "f(a)+f(b)", "max f" }, 0));
        list.Add(new Item(217, 13, "Редица 1/n² граница?", new[] { "няма", "0", "1", "∞" }, 1));
        list.Add(new Item(218, 14, "Ax = λx дефинира:", new[] { "само 2×2", "не съществува", "собствена стойност/вектор", "само λ=0" }, 2));
        list.Add(new Item(219, 14, "Ортогонални: u·v = ?", new[] { "0", "1", "-1", "||u||" }, 0));
        list.Add(new Item(220, 14, "Базис на R²:", new[] { "2 линейно независими", "1 вектор", "3 вектора", "0" }, 0));
        list.Add(new Item(221, 14, "det(I) = ?", new[] { "1", "0", "-1", "n" }, 0));
        list.Add(new Item(222, 14, "Обратна матрица при det ≠ ?", new[] { "∞", "0", "1", "-1" }, 1));
        list.Add(new Item(223, 14, "Ker T = ?", new[] { "{T(v)}", "образът", "рангът", "{v | T(v)=0}" }, 3));
        list.Add(new Item(224, 14, "Следа на матрица:", new[] { "произведение", "сума по диагонала", "det", "ранг" }, 1));
        list.Add(new Item(225, 14, "det|2 0; 0 4| = ?", new[] { "8", "6", "0", "4" }, 0));
        list.Add(new Item(226, 14, "det|1 2; 3 4| = ?", new[] { "-10", "-2", "10", "2" }, 1));
        list.Add(new Item(227, 14, "||v||₂ = ?", new[] { "det", "√(Σ v_i²)", "max |v_i|", "Σ|v_i|" }, 1));
        list.Add(new Item(228, 15, "P(A∪B) = ?", new[] { "P(A)+P(B)", "P(A)P(B)", "1", "P(A)+P(B)−P(A∩B)" }, 3));
        list.Add(new Item(229, 15, "Байес свързва:", new[] { "дисперсии", "корелации", "P(A|B) и P(B|A)", "само средни" }, 2));
        list.Add(new Item(230, 15, "Дисперсията е:", new[] { "E[(X−μ)²]", "E[X]", "медиана", "мода" }, 0));
        list.Add(new Item(231, 15, "ЦГТ:", new[] { "средното ≈ нормално при голямо n", "само монета", "крайни множества", "не важи" }, 0));
        list.Add(new Item(232, 15, "|ρ| ≤ ?", new[] { "2", "∞", "1", "0" }, 2));
        list.Add(new Item(233, 15, "Бернули:", new[] { "3 изхода", "непрекъснати", "2 изхода", "∞ изхода" }, 2));
        list.Add(new Item(234, 15, "Поасон моделира:", new[] { "равномерно", "брой събития за интервал", "само монета", "нормално" }, 1));
        list.Add(new Item(235, 15, "Линейна регресия минимизира:", new[] { "сума на квадратите на грешките", "сума |грешки|", "max грешка", "медиана" }, 0));
        list.Add(new Item(236, 15, "P(ези) при честна монета?", new[] { "1/2", "0", "1", "2" }, 0));
        list.Add(new Item(237, 15, "Средно на 2, 4, 6?", new[] { "4", "3", "5", "6" }, 0));
        return list;
    }

    public static string BandLabel(int gradeBand) => gradeBand switch
    {
        1 => "1. клас",
        2 => "2. клас",
        3 => "3. клас",
        4 => "4. клас",
        5 => "5. клас",
        6 => "6. клас",
        7 => "7. клас",
        8 => "8. клас",
        9 => "9. клас",
        10 => "10. клас",
        11 => "11. клас",
        12 => "12. клас",
        13 => "Висша математика · част 1",
        14 => "Висша математика · част 2",
        _ => "Висша математика · част 3"
    };

    public static List<Item> PickBand(int gradeBand, int take, Random rng)
    {
        var pool = All.Where(q => q.GradeBand == gradeBand).ToList();
        if (pool.Count == 0) return new List<Item>();
        for (int i = pool.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }
        return pool.Take(Math.Min(take, pool.Count)).ToList();
    }

    public static List<Item> BuildAttempt(int perBand = 10)
    {
        var rng = new Random(Guid.NewGuid().GetHashCode());
        var set = new List<Item>(perBand * 15);
        for (int band = 1; band <= 15; band++)
            set.AddRange(PickBand(band, perBand, rng));
        return set;
    }
}
