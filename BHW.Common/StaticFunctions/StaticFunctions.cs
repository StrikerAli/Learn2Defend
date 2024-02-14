using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BHW.Common.StaticFunctions
{
	public static class StaticFunctions
	{
		public static int SumOfNumbers(this List<int> marks)
		{ 
			int sum = 0;
			foreach (var mark in marks) 
			{
				sum += mark;
			}
			return sum;
		}
		public static TimeSpan SumTime(this List<string> times)
		{ 
		   TimeSpan timeSpan = TimeSpan.Zero;
			foreach (var time in times) 
			{
				if (TimeSpan.TryParse(time,out TimeSpan value))
				{
					timeSpan.Add(value);
				}
			}
			return timeSpan;
		}
		public static decimal CalculatePhishingRisk(decimal total, decimal totalClicks)
		{
			if (total != 0 && totalClicks != 0)
			{
				decimal passingPercenate = (decimal)(totalClicks / total * 100);
				return Math.Round(100 - passingPercenate,2);
			}
			return 0;
		}
		public static decimal CalculateGrowth(decimal currentMonth, decimal lastMonth)
		{
			if (currentMonth != 0 && lastMonth != 0)
			{
				return Math.Round((currentMonth - lastMonth / lastMonth) * 100,2);
			}
			return 0;
		}
		public static decimal CalculateTrainingRisk(TimeSpan totalTime, TimeSpan watchedTime)
		{
			if (totalTime.TotalSeconds != 0 && watchedTime.TotalSeconds != 0)
			{
				decimal percenatage = (decimal)Math.Min(Math.Max((watchedTime.TotalSeconds / totalTime.TotalSeconds) * 100, 0), 100);
				return Math.Round(percenatage - 100, 2);
			}
			return 0;
		}
		public static decimal CalculateTrainingAveragePercentage(TimeSpan totalTime, TimeSpan watchedTime)
		{
			if (totalTime.TotalSeconds != 0 && watchedTime.TotalSeconds != 0)
			{
				decimal percenatage = (decimal)Math.Min(Math.Max((watchedTime.TotalSeconds / totalTime.TotalSeconds) * 100, 0), 100);
				return Math.Round(percenatage, 2);
			}
			return 0;
		}
		public static decimal CalculateAssessmentRisk(decimal totalMarks, decimal obtainedMarks)
		{
			if (totalMarks != 0 && obtainedMarks != 0)
			{
				decimal totalPercentage = (obtainedMarks / totalMarks) * 100;
				return Math.Round(100 - totalPercentage, 2);
			}
			return 0;
		}
		public static decimal CalcualteOverallRisk(this List<decimal> values)
		{
			if (values.Any())
			{
				return Math.Round(values.Sum(x => x) / values.Count(),2);
			}
			return 0;
		}
        public static decimal CalculateAveragePercentage(decimal total, decimal totalClicks)
        {
            if (total != 0 && totalClicks != 0)
            {
                decimal passingPercenate = (decimal)(totalClicks / total * 100);
                return Math.Round(passingPercenate, 2);
            }
            return 0;
        }
    }
}
