using System.Collections.ObjectModel;
using System.ComponentModel;

namespace HAR_Final_version
{
    public class ExerciseChartItem
    {
        public string Day { get; set; }
        public int DeltoidReps { get; set; }
        public int UpperArmReps { get; set; }
        public int LowerArmReps { get; set; }
        public double Time { get; set; }

        public int Reps => DeltoidReps + UpperArmReps + LowerArmReps;
        public bool IsFatigued => Reps > 41;

        public string FatigueLevel => Reps > 40 ? "High" :
                                       Reps > 38 ? "Medium" : "Low";
    }

    public class MuscleActivationItem
    {
        public string Region { get; set; }
        public double Percentage { get; set; }
    }

    public class MuscleActivationDistribution
    {
        public string Region { get; set; }
        public List<double> Values { get; set; }
    }

    public class PerformanceSummaryViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<ExerciseChartItem> _chartWithFatigue;

        //public ObservableCollection<ExerciseChartItem> ChartWithFatigue { get; set; } = new();
        public ObservableCollection<ExerciseChartItem> ChartWithFatigue {
            get => _chartWithFatigue;
            set
            {
                _chartWithFatigue = value;
                OnPropertyChanged(nameof(ChartWithFatigue));
            }
        }

        public ObservableCollection<ExerciseChartItem> BarChartWithFatigue { get; set; } = new();


        public ObservableCollection<Brush> CustomBrushes { get; set; } = new();
        public ObservableCollection<MuscleActivationItem> MuscleActivations { get; set; } = new();
        public ObservableCollection<MuscleActivationDistribution> MuscleDistributions { get; set; } = new();
        public List<Brush> PieChartBrushes { get; set; }

        public ObservableCollection<string> ExerciseList { get; set; } = new()
        {
        "EX01 - Dumbbell Shoulder Press", "Squat", "Plank", "Barbell Curl"
        };

        private string _selectedExercise;
        public string SelectedExercise
        {
            get => _selectedExercise;
            set
            {
                if (_selectedExercise != value)
                {
                    _selectedExercise = value;
                    OnPropertyChanged(nameof(SelectedExercise));
                }
            }
        }

        private string _selectedTab = "Week";
        public string SelectedTab
        {
            get => _selectedTab;
            set
            {
                if (_selectedTab != value)
                {
                    _selectedTab = value;
                    OnPropertyChanged(nameof(SelectedTab));
                }
            }
        }

        public PerformanceSummaryViewModel()
        {
            //LoadWeekData();
            ChartWithFatigue = new();
            BarChartWithFatigue = new();

            // Định nghĩa màu sắc cho từng phần
            PieChartBrushes = new List<Brush>
            {
                new SolidColorBrush(Color.FromArgb("#C1D7EC")), // Deltoid
                new SolidColorBrush(Color.FromArgb("#EDC2EF")), // Upper Arm
                new SolidColorBrush(Color.FromArgb("#23A8DA"))  // Lower Arm
            };
            OnPropertyChanged(nameof(PieChartBrushes));
        }

        public void LoadDayData()
        {
            ChartWithFatigue.Clear();
            CustomBrushes.Clear();

            var item = new ExerciseChartItem
            {
                Day = "Today",
                DeltoidReps = 12,
                UpperArmReps = 18,
                LowerArmReps = 10,
                Time = 14
            };

            ChartWithFatigue.Add(item);
            CustomBrushes.Add(BrushForReps(item.Reps));

            MuscleActivations.Clear();
            MuscleActivations.Add(new MuscleActivationItem { Region = "Deltoid", Percentage = 35 });
            MuscleActivations.Add(new MuscleActivationItem { Region = "Upper Arm", Percentage = 45 });
            MuscleActivations.Add(new MuscleActivationItem { Region = "Lower Arm", Percentage = 20 });

            MuscleDistributions.Clear();
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Deltoid",
                Values = new List<double> { 60, 62, 65, 66, 70 }
            });
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Upper Arm",
                Values = new List<double> { 58, 60, 63, 65, 67 }
            });
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Lower Arm",
                Values = new List<double> { 45, 47, 49, 50, 52 }
            });
        }

        public void LoadWeekData()
        {
            ChartWithFatigue.Clear();
            BarChartWithFatigue.Clear();
            CustomBrushes.Clear();

            string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
            int[] deltoid = { 65, 67, 66, 71, 68, 67, 69 };
            int[] upperArm = { 25, 20, 22, 22, 27, 19, 21 };
            int[] lowerArm = { 10, 13, 12, 7, 5, 14, 10 };
            double[] time = { 102, 108, 116, 128, 137, 143, 156 };

            for (int i = 0; i < 7; i++)
            {
                var item = new ExerciseChartItem
                {
                    Day = days[i],
                    DeltoidReps = deltoid[i],
                    UpperArmReps = upperArm[i],
                    LowerArmReps = lowerArm[i],
                    Time = time[i]
                };
                ChartWithFatigue.Add(item);
            }

            int[] deltoid2 = { 20, 22, 18, 24, 25, 27, 30 };
            int[] upperArm2 = { 10, 10, 11, 10, 8, 8, 9 };
            int[] lowerArm2 = { 10, 8, 11, 8, 5, 5, 3 };
            double[] time2 = { 62, 60, 61, 63, 57, 60, 62 };
            for (int j = 0; j < 7; j++)
            {
                var item2 = new ExerciseChartItem
                {
                    Day = days[j],
                    DeltoidReps = deltoid2[j],
                    UpperArmReps = upperArm2[j],
                    LowerArmReps = lowerArm2[j],
                    Time = time2[j]
                };

                BarChartWithFatigue.Add(item2);
                CustomBrushes.Add(BrushForReps(item2.Reps));
            }


            MuscleActivations.Clear();
            MuscleActivations.Add(new MuscleActivationItem { Region = "Deltoid ", Percentage = 68 });
            MuscleActivations.Add(new MuscleActivationItem { Region = "Upper Arm", Percentage = 22 });
            MuscleActivations.Add(new MuscleActivationItem { Region = "Lower Arm", Percentage = 10 });

            MuscleDistributions.Clear();
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Deltoid",
                Values = new List<double> { 60, 65, 70, 75, 80 }
            });
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Upper Arm",
                Values = new List<double> { 25, 30, 20, 20, 15 }
            });
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Lower Arm",
                Values = new List<double> { 15, 5, 10, 5, 5 }
            });


        }

        //public void LoadWeekData()
        //{
        //    ChartWithFatigue.Clear();
        //    CustomBrushes.Clear();

        //    string[] days = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        //    int[] deltoid = { 60, 65, 60, 70, 75, 80, 80 };
        //    int[] upperArm = { 20, 15, 25, 15, 15, 10, 15 };
        //    int[] lowerArm = { 20, 20, 15, 15, 10, 10, 5 };
        //    double[] time = { 102, 108, 116, 128, 137, 143, 156 };

        //    for (int i = 0; i < 7; i++)
        //    {
        //        var item = new ExerciseChartItem
        //        {
        //            Day = days[i],
        //            DeltoidReps = deltoid[i],
        //            UpperArmReps = upperArm[i],
        //            LowerArmReps = lowerArm[i],
        //            Time = time[i]
        //        };

        //        ChartWithFatigue.Add(item);
        //        CustomBrushes.Add(BrushForReps(item.Reps));
        //    }

        //    MuscleActivations.Clear();
        //    MuscleActivations.Add(new MuscleActivationItem { Region = "Deltoid ", Percentage = 62 });
        //    MuscleActivations.Add(new MuscleActivationItem { Region = "Upper Arm", Percentage = 20 });
        //    MuscleActivations.Add(new MuscleActivationItem { Region = "Lower Arm", Percentage = 18 });

        //    MuscleDistributions.Clear();
        //    MuscleDistributions.Add(new MuscleActivationDistribution
        //    {
        //        Region = "Deltoid",
        //        Values = new List<double> { 60, 65, 70, 75, 80 }
        //    });
        //    MuscleDistributions.Add(new MuscleActivationDistribution
        //    {
        //        Region = "Upper Arm",
        //        Values = new List<double> { 25, 30, 20, 20, 15 }
        //    });
        //    MuscleDistributions.Add(new MuscleActivationDistribution
        //    {
        //        Region = "Lower Arm",
        //        Values = new List<double> { 15, 5, 10, 5, 5 }
        //    });
        //}

        public void LoadMonthData()
        {
            ChartWithFatigue.Clear();
            CustomBrushes.Clear();
            var random = new Random();

            for (int i = 1; i <= 30; i++)
            {
                // Tổng reps tăng dần nhẹ
                int totalReps = 40 + i / 2 + random.Next(-2, 3); // từ ~40 đến ~60

                // Trộn tỷ lệ cơ bắp: tạo 3 hệ số ngẫu nhiên có tổng gần 1
                double w1 = random.NextDouble(); // Deltoid
                double w2 = random.NextDouble(); // UpperArm
                double w3 = random.NextDouble(); // LowerArm

                double sum = w1 + w2 + w3;
                w1 /= sum;
                w2 /= sum;
                w3 /= sum;

                // Tính reps cho từng nhóm cơ
                int deltoid = (int)(totalReps * w1);
                int upperArm = (int)(totalReps * w2);
                int lowerArm = totalReps - deltoid - upperArm; // còn lại

                ChartWithFatigue.Add(new ExerciseChartItem
                {
                    Day = DateTime.Today.AddDays(i - 30).ToString("MMM dd"),
                    DeltoidReps = deltoid,
                    UpperArmReps = upperArm,
                    LowerArmReps = lowerArm,
                    Time = 10 + (i * 0.6) + (Math.Sin(i * 0.4) * 2) + (i % 3)
                });
                CustomBrushes.Add(BrushForReps(totalReps));
            }

            // Pie chart giữ nguyên tổng hợp trong tháng
            MuscleActivations.Clear();
            MuscleActivations.Add(new MuscleActivationItem { Region = "Deltoid", Percentage = 28 });
            MuscleActivations.Add(new MuscleActivationItem { Region = "Upper Arm", Percentage = 42 });
            MuscleActivations.Add(new MuscleActivationItem { Region = "Lower Arm", Percentage = 30 });

            MuscleDistributions.Clear();
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Deltoid",
                Values = new List<double> { 50, 55, 60, 62, 65, 67, 70 }
            });
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Upper Arm",
                Values = new List<double> { 60, 63, 65, 67, 70, 72, 75 }
            });
            MuscleDistributions.Add(new MuscleActivationDistribution
            {
                Region = "Lower Arm",
                Values = new List<double> { 45, 48, 50, 52, 55, 58, 60 }
            });
        }

        private Brush BrushForReps(int reps)
        {
            if (reps > 41)
                return new SolidColorBrush(Color.FromArgb("#D32F2F")); // High fatigue - red
            if (reps > 39)
                return new SolidColorBrush(Color.FromArgb("#EF9A9A")); // Medium fatigue
            return new SolidColorBrush(Color.FromArgb("#FFCDD2"));     // Low fatigue
        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
