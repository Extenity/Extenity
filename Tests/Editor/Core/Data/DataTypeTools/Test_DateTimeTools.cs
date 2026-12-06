using System;
using System.Globalization;
using System.Threading;
using Extenity.DataToolbox;
using Extenity.Testing;
using NUnit.Framework;

namespace ExtenityTests.DataToolbox
{

	public class Test_DateTimeTools : ExtenityTestBase
	{
		#region Formatted String

		// 2026.12.06 14:05:33 and 1234567 ticks, which is 0.1234567 seconds. Built from ticks so that every fraction
		// digit is exact. The seventh digit shows that the fraction is cut, not rounded.
		private static readonly DateTime SampleDateTime = new DateTime(new DateTime(2026, 12, 6, 14, 5, 33).Ticks + 1234567);

		[Test]
		public void FormattedStrings()
		{
			AssertFormattedStrings();
		}

		[Test]
		public void FormattedStrings_UnderACultureWithANonGregorianCalendar_StillWriteTheGregorianYear()
		{
			// Um Al Qura calendar
			RunInCultureThatChangesTheSpelling("ar-SA", AssertFormattedStrings);
			// Thai Buddhist calendar
			RunInCultureThatChangesTheSpelling("th-TH", AssertFormattedStrings);
		}

		[Test]
		public void FormattedStrings_UnderACultureWhoseTimeSeparatorIsNotAColon_StillWriteAColon()
		{
			var culture = CultureInfo.GetCultureInfo("fi-FI");
			Assert.AreNotEqual(":", culture.DateTimeFormat.TimeSeparator, "The culture chosen for the test has a colon as its time separator.");

			RunInCultureThatChangesTheSpelling("fi-FI", AssertFormattedStrings);
		}

		private static void AssertFormattedStrings()
		{
			Assert.AreEqual("2026.12.06 14:05:33", SampleDateTime.ToDottedDateTime());
			Assert.AreEqual("2026.12.06 14:05:33.123", SampleDateTime.ToDottedDateTimeWithMilliseconds());
			Assert.AreEqual("2026.12.06 14:05:33.123456", SampleDateTime.ToDottedDateTimeWithMicroseconds());

			Assert.AreEqual("2026.12.06 14.05.33", SampleDateTime.ToDottedFileNameDateTime());
			Assert.AreEqual("2026.12.06 14.05.33.123", SampleDateTime.ToDottedFileNameDateTimeWithMilliseconds());
			Assert.AreEqual("2026.12.06 14.05.33.123456", SampleDateTime.ToDottedFileNameDateTimeWithMicroseconds());

			Assert.AreEqual("2026-12-06_14-05-33", SampleDateTime.ToDashedFileNameDateTime());
			Assert.AreEqual("2026-12-06_14-05-33-123", SampleDateTime.ToDashedFileNameDateTimeWithMilliseconds());
			Assert.AreEqual("2026-12-06_14-05-33-123456", SampleDateTime.ToDashedFileNameDateTimeWithMicroseconds());
		}

		/// <summary>
		/// Runs the action with the given culture as the culture of the current thread, and puts the earlier culture
		/// back afterwards. Checks first that the culture really writes the sample date differently from the
		/// invariant culture, since the culture data of a runtime may differ from that of another, and a culture
		/// that changes nothing would let a test pass without showing anything.
		/// </summary>
		private static void RunInCultureThatChangesTheSpelling(string cultureName, Action action)
		{
			const string format = "yyyy.MM.dd HH:mm:ss";
			var culture = CultureInfo.GetCultureInfo(cultureName);
			Assert.AreNotEqual(
				SampleDateTime.ToString(format, CultureInfo.InvariantCulture),
				SampleDateTime.ToString(format, culture),
				$"The culture '{cultureName}' chosen for the test writes the date the same as the invariant culture.");

			var thread = Thread.CurrentThread;
			var previousCulture = thread.CurrentCulture;
			try
			{
				thread.CurrentCulture = culture;
				action();
			}
			finally
			{
				thread.CurrentCulture = previousCulture;
			}
		}

		#endregion
	}

}
