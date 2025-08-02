using StringTools;

namespace DateTools;

public class ClsDate
{
    private short _Day = 1;
    private short _Month = 1;
    private short _Year = 1900;

    public ClsDate()
    {
        DateTime now = DateTime.Now;
        _Day = (short)now.Day;
        _Month = (short)now.Month;
        _Year = (short)now.Year;
    }
    public ClsDate(string Date)
    {
        List<string> LDate = clsString.Split(Date, "/");
        _Day = short.Parse(LDate[0]);
        _Month = short.Parse(LDate[1]);
        _Year = short.Parse(LDate[2]);
    }
    public ClsDate(short Day, short Month, short Year)
    {
        _Day = Day;
        _Month = Month;
        _Year = Year;
    }
    public ClsDate(short DateOrderInYear, short Year)
    {
        ClsDate Date = GetDateFromDayOrderInYear(DateOrderInYear, Year);
        _Day = Date.Day;
        _Month = Date.Month;
        _Year = Date.Year;
    }
    public short Day
    {
        get { return _Day; }
        set { _Day = value; }
    }
    public short Month
    {
        get { return _Month; }
        set { _Month = value; }
    }
    public short Year
    {
        get { return _Year; }
        set { _Year = value; }
    }
    public void Print()
    {
        Console.WriteLine($"{DateToString()}");
    }
    public static ClsDate GetSystemDate()
    {
        DateTime Now = DateTime.Now;
        ClsDate Date = new ClsDate();
        Date.Day = (short)Now.Day;
        Date.Month = (short)Now.Month;
        Date.Year = (short)Now.Year;
        return Date;
    }
    public static string GetSystemDateTimeString()
    {
        DateTime Now = DateTime.Now;
        short Day, Month, Year, Hour, Minute, Second;
        Day = (short)Now.Day;
        Month = (short)Now.Month;
        Year = (short)Now.Year;
        Hour = (short)Now.Hour;
        Minute = (short)Now.Minute;
        Second = (short)Now.Second;
        return $"{Day}/{Month}/{Year} - {Hour}:{Minute}:{Second}";
    }
    public static bool IsValidDate(ClsDate Date)
    {
        if (Date.Day < 1 || Date.Day > 31)
            return false;
        if (Date.Month < 1 || Date.Month > 12)
            return false;
        if (Date.Month == 2)
        {
            if (IsLeapYear(Date.Year))
            {
                if (Date.Day > 29)
                    return false;
            }
            else
            {
                if (Date.Day > 28)
                    return false;
            }
        }
        short DaysInMonth = NumberOfDaysInAMonth(Date.Month, Date.Year);
        if (Date.Day > DaysInMonth)
            return false;
        return true;
    }
    public bool IsValid()
    {
        return IsValidDate(this);
    }
    public static string DateToString(ClsDate Date)
    {
        return $"{Date.Day} / {Date.Month} / {Date.Year}";
    }
    public string DateToString()
    {
        return DateToString(this);
    }
    public static bool IsLeapYear(short Year)
    {
        return (Year % 4 == 0 && Year % 100 != 0) || (Year % 400 == 0);
    }
    public bool IsLeapYear()
    {
        return IsLeapYear(_Year);
    }
    public static short NumberOfDaysInAYear(short Year)
    {
        return (short)(IsLeapYear(Year) ? 365 : 364);
    }
    public short NumberOfDaysInAYear()
    {
        return NumberOfDaysInAYear(_Year);
    }
    public static short NumberOfHoursInAYear(short Year)
    {
        return (short)(NumberOfDaysInAYear(Year) * 24);
    }
    public short NumberOfHoursInAYear()
    {
        return NumberOfHoursInAYear(_Year);
    }
    public static short NumberOfMinutesInAYear(short Year)
    {
        return (short)(NumberOfHoursInAYear(Year) * 60);
    }
    public short NumberOfMinutesInAYear()
    {
        return NumberOfMinutesInAYear(_Year);
    }
    public static short NumberOfSecondsInAYear(short Year)
    {
        return (short)(NumberOfMinutesInAYear(Year) * 60);
    }
    public short NumberOfSecondsInAYear()
    {
        return NumberOfSecondsInAYear(_Year);
    }
    public static short NumberOfDaysInAMonth(short Month, short Year)
    {
        if (Month < 1 || Month > 12)
            return 0;
        short[] NumberOfDays = new short[] { 31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31 };
        return (short)((Month == 2) ? (IsLeapYear(Year) ? 29 : 28) : NumberOfDays[Month - 1]);
    }
    public short NumberOfDaysInAMonth()
    {
        return NumberOfDaysInAMonth(_Month, _Year);
    }
    public static short NumberOfHoursInAMonth(short Month, short Year)
    {
        return (short)(NumberOfDaysInAMonth(Month, Year) * 24);
    }
    public short NumberOfHoursInAMonth()
    {
        return NumberOfHoursInAMonth(_Month, _Year);
    }
    public static short NumberOfMinutesInAMonth(short Month, short Year)
    {
        return (short)(NumberOfHoursInAMonth(Month, Year) * 60);
    }
    public short NumberOfMinutesInAMonth()
    {
        return NumberOfMinutesInAMonth(_Month, _Year);
    }
    public static short NumberOfSecondsInAMonth(short Month, short Year)
    {
        return (short)(NumberOfMinutesInAMonth(Month, Year) * 60);
    }
    public short NumberOfSecondsInAMonth()
    {
        return NumberOfSecondsInAMonth(_Month, _Year);
    }
    public static short DayOfWeekOrder(short Day, short Month, short Year)
    {
        short a, y, m;
        a = (short)((14 - Month) / 12);
        y = (short)(Year - a);
        m = (short)(Month + (12 * a) - 2);
        return (short)((Day + y + (y / 4) - (y / 100) + (y / 400) + ((31 * m) / 12)) % 7);
    }
    public short DayOfWeekOrder()
    {
        return DayOfWeekOrder(_Day, _Month, _Year);
    }
    public static string DayShortName(short DayOfWeekOrder)
    {
        string[] ArrDayShortNames = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        return ArrDayShortNames[DayOfWeekOrder];
    }
    public static string DayShortName(short Day, short Month, short Year)
    {
        string[] ArrDayShortNames = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        return ArrDayShortNames[DayOfWeekOrder(Day, Month, Year)];
    }
    public string DayShortName()
    {
        string[] ArrDayShortNames = new string[] { "Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat" };
        return ArrDayShortNames[DayOfWeekOrder(_Day, _Month, _Year)];
    }
    public static string MonthShortName(short MonthNumber)
    {
        string[] Months = new string[] { "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };
        return Months[MonthNumber - 1];
    }
    public string MonthShortName()
    {
        return MonthShortName(_Month);
    }
    public static void PrintMonthCalendar(short Month, short Year)
    {
        int NumberOfDays;
        int Current = DayOfWeekOrder(1, Month, Year);
        NumberOfDays = NumberOfDaysInAMonth(Month, Year);
        Console.WriteLine($"\n  _______________{MonthShortName(Month)}_______________\n");
        Console.WriteLine($"  Sun  Mon  Tue  Wed  Thu  Fri  Sat");
        int i;
        for (i = 0; i < Current; i++)
            Console.Write($"     ");
        for (int j = 1; j <= NumberOfDays; j++)
        {
            Console.Write($"{j.ToString().PadLeft(5)}");
            if (++i == 7)
            {
                i = 0;
                Console.Write("\n");
            }
        }
        Console.WriteLine($"\n  _________________________________\n");
    }
    public void PrintMonthCalendar()
    {
        PrintMonthCalendar(_Month, _Year);
    }
    public static void PrintYearCalendar(short Year)
    {
        Console.WriteLine($"\n  _________________________________\n");
        Console.WriteLine($"           Calendar - {Year}\n");
        Console.WriteLine($"  _________________________________\n");
        for (short i = 1; i <= 12; i++)
        {
            PrintMonthCalendar(i, Year);
        }
    }
    public void PrintYearCalendar()
    {
        Console.WriteLine($"\n  _________________________________\n");
        Console.WriteLine($"           Calendar - {_Year}\n");
        Console.WriteLine($"  _________________________________\n");
        for (short i = 1; i <= 12; i++)
        {
            PrintMonthCalendar(i, _Year);
        }
    }
    public static short DaysFromTheBeginingOfTheYear(short Day, short Month, short Year)
    {
        short TotalDays = 0;
        for (short i = 0; i <= Month - 1; i++)
        {
            TotalDays += NumberOfDaysInAMonth(i, Year);
        }
        TotalDays += Day;
        return TotalDays;
    }
    public short DaysFromTheBeginingOfTheYear()
    {
        short TotalDays = 0;
        for (short i = 0; i <= _Month - 1; i++)
        {
            TotalDays += NumberOfDaysInAMonth(i, _Year);
        }
        TotalDays += _Day;
        return TotalDays;
    }
    public static ClsDate GetDateFromDayOrderInYear(short DateOrderInYear, short Year)
    {
        ClsDate Date = new ClsDate();
        short RemainingDays = DateOrderInYear;
        short MonthDays = 0;
        Date.Year = Year;
        Date.Month = 1;
        while (true)
        {
            MonthDays = NumberOfDaysInAMonth(Date.Month, Year);
            if (RemainingDays > MonthDays)
            {
                RemainingDays -= MonthDays;
                Date.Month++;
            }
            else
            {
                Date.Day = RemainingDays;
                break;
            }
        }
        return Date;
    }
    public void AddDays(short Days)
    {
        short RemainingDays = (short)(Days + DaysFromTheBeginingOfTheYear(_Day, _Month, _Year));
        short MonthDays = 0;
        _Month = 1;
        while (true)
        {
            MonthDays = NumberOfDaysInAMonth(_Month, _Year);
            if (RemainingDays > MonthDays)
            {
                RemainingDays -= MonthDays;
                _Month++;
                if (_Month > 12)
                {
                    _Month = 1;
                    _Year++;
                }
            }
            else
            {
                _Day = RemainingDays;
                break;
            }
        }
    }
    public static bool IsDate1BeforeDate2(ClsDate Date1, ClsDate Date2)
    {
        return (Date1.Year < Date2.Year) ? true : ((Date1.Year == Date2.Year) ? (Date1.Month < Date2.Month ? true : (Date1.Month == Date2.Month ? Date1.Day < Date2.Day : false)) : false);
    }
    public bool IsDate1BeforeDate2(ClsDate Date2)
    {
        return IsDate1BeforeDate2(this, Date2);
    }
    public static bool IsDate1EqualDate2(ClsDate Date1, ClsDate Date2)
    {
        return Date1.Day == Date2.Day && Date1.Month == Date2.Month && Date1.Year == Date2.Year;
    }
    public bool IsDate1EqualDate2(ClsDate Date2)
    {
        return IsDate1EqualDate2(this, Date2);
    }
    public static bool IsDate1AfterDate2(ClsDate Date1, ClsDate Date2)
    {
        return (!IsDate1BeforeDate2(Date1, Date2) && !IsDate1EqualDate2(Date1, Date2));
    }
    public bool IsDate1AfterDate2(ClsDate Date2)
    {
        return IsDate1AfterDate2(this, Date2);
    }
    public static bool IsLastDayInMonth(ClsDate Date)
    {
        return Date.Day == NumberOfDaysInAMonth(Date.Month, Date.Year);
    }
    public bool IsLastDayInMonth()
    {
        return IsLastDayInMonth(this);
    }
    public static bool IsLastMonthInYear(ClsDate Date)
    {
        return Date.Month == 12;
    }
    public static ClsDate AddOneDay(ClsDate Date)
    {
        if (IsLastDayInMonth(Date))
        {
            Date.Day = 1;
            if (IsLastMonthInYear(Date))
            {
                Date.Month = 1;
                Date.Year++;
            }
            else
            {
                Date.Month++;
            }
        }
        else
        {
            Date.Day++;
        }
        return Date;
    }
    public void AddOneDay()
    {
        ClsDate newDate = AddOneDay(this);
        this.Day = newDate.Day;
        this.Month = newDate.Month;
        this.Year = newDate.Year;
    }
    public static void SwapDates(ref ClsDate Date1, ref ClsDate Date2)
    {
        ClsDate TempDate = Date1;
        Date1 = Date2;
        Date2 = TempDate;
    }
    public static int GetDifferenceInDays(ClsDate Date1, ClsDate Date2, bool IncludeEndDay = false)
    {
        int Days = 0;
        short SwapFlagValue = 1;
        if (!IsDate1BeforeDate2(Date1, Date2))
        {
            SwapDates(ref Date1, ref Date2);
            SwapFlagValue = -1;
        }
        while (IsDate1BeforeDate2(Date1, Date2))
        {
            Days++;
            Date1 = AddOneDay(Date1);
        }
        return IncludeEndDay ? ++Days * SwapFlagValue : Days * SwapFlagValue;
    }
    public int GetDifferenceInDays(ClsDate Date2, bool IncludeEndDay = false)
    {
        return GetDifferenceInDays(this, Date2, IncludeEndDay);
    }
    public static short CalculateMyAgeInDays(ClsDate DateOfBirth)
    {
        return (short)GetDifferenceInDays(DateOfBirth, GetSystemDate(), true);
    }
    public static ClsDate IncreaseDateByOneWeek(ClsDate Date)
    {
        for (short i = 1; i <= 7; i++)
        {
            Date = AddOneDay(Date);
        }
        return Date;
    }
    public void IncreaseDateByOneWeek()
    {
        ClsDate updated = IncreaseDateByOneWeek(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByXWeeks(short Weeks, ClsDate Date)
    {
        for (short i = 1; i <= Weeks; i++)
        {
            Date = IncreaseDateByOneWeek(Date);
        }
        return Date;
    }
    public void IncreaseDateByXWeeks(short Weeks)
    {
        ClsDate updated = IncreaseDateByXWeeks(Weeks, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByOneMonth(ClsDate Date)
    {
        if (Date.Month == 12)
        {
            Date.Month = 1;
            Date.Year++;
        }
        else
        {
            Date.Month++;
        }
        short NumberOfDaysInCurrentMonth = NumberOfDaysInAMonth(Date.Month, Date.Year);
        if (Date.Day > NumberOfDaysInCurrentMonth)
        {
            Date.Day = NumberOfDaysInCurrentMonth;
        }
        return Date;
    }
    public void IncreaseDateByOneMonth()
    {
        ClsDate updated = IncreaseDateByOneMonth(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByXDays(short Days, ClsDate Date)
    {
        for (short i = 1; i <= Days; i++)
        {
            Date = AddOneDay(Date);
        }
        return Date;
    }
    public void IncreaseDateByXDays(short Days)
    {
        ClsDate updated = IncreaseDateByXDays(Days, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByXMonths(short Months, ClsDate Date)
    {
        for (short i = 1; i <= Months; i++)
        {
            Date = IncreaseDateByOneMonth(Date);
        }
        return Date;
    }
    public void IncreaseDateByXMonths(short Months)
    {
        ClsDate updated = IncreaseDateByXMonths(Months, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByOneYear(ClsDate Date)
    {
        Date.Year++;
        return Date;
    }
    public void IncreaseDateByOneYear()
    {
        ClsDate updated = IncreaseDateByOneYear(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByXYears(short Years, ClsDate Date)
    {
        Date.Year += Years;
        return Date;
    }
    public void IncreaseDateByXYears(short Years)
    {
        ClsDate updated = IncreaseDateByXYears(Years, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByOneDecade(ClsDate Date)
    {
        Date.Year += 10;
        return Date;
    }
    public void IncreaseDateByOneDecade()
    {
        ClsDate updated = IncreaseDateByOneDecade(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByXDecades(short Decades, ClsDate Date)
    {
        Date.Year += (short)(Decades * 10);
        return Date;
    }
    public void IncreaseDateByXDecades(short Decades)
    {
        ClsDate updated = IncreaseDateByXDecades(Decades, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByOneCentury(ClsDate Date)
    {
        Date.Year += 100;
        return Date;
    }
    public void IncreaseDateByOneCentury()
    {
        ClsDate updated = IncreaseDateByOneCentury(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate IncreaseDateByOneMillennium(ClsDate Date)
    {
        Date.Year += 1000;
        return Date;
    }
    public void IncreaseDateByOneMillennium()
    {
        ClsDate updated = IncreaseDateByOneMillennium(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByOneDay(ClsDate Date)
    {
        if (Date.Day == 1)
        {
            if (Date.Month == 1)
            {
                Date.Month = 12;
                Date.Day = 31;
                Date.Year--;
            }
            else
            {
                Date.Month--;
                Date.Day = NumberOfDaysInAMonth(Date.Month, Date.Year);
            }
        }
        else
        {
            Date.Day--;
        }
        return Date;
    }
    public void DecreaseDateByOneDay()
    {
        ClsDate newDate = DecreaseDateByOneDay(this);
        this.Day = newDate.Day;
        this.Month = newDate.Month;
        this.Year = newDate.Year;
    }
    public static ClsDate DecreaseDateByOneWeek(ClsDate Date)
    {
        for (short i = 1; i <= 7; i++)
        {
            Date = DecreaseDateByOneDay(Date);
        }
        return Date;
    }
    public void DecreaseDateByOneWeek()
    {
        ClsDate updated = DecreaseDateByOneWeek(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByXWeeks(short Weeks, ClsDate Date)
    {
        for (short i = 1; i <= Weeks; i++)
        {
            Date = DecreaseDateByOneWeek(Date);
        }
        return Date;
    }
    public void DecreaseDateByXWeeks(short Weeks)
    {
        ClsDate updated = DecreaseDateByXWeeks(Weeks, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByOneMonth(ClsDate Date)
    {
        if (Date.Month == 1)
        {
            Date.Month = 12;
            Date.Year--;
        }
        else
        {
            Date.Month--;
        }
        short NumberOfDaysInCurrentMonth = NumberOfDaysInAMonth(Date.Month, Date.Year);
        if (Date.Day > NumberOfDaysInCurrentMonth)
        {
            Date.Day = NumberOfDaysInCurrentMonth;
        }
        return Date;
    }
    public void DecreaseDateByOneMonth()
    {
        ClsDate updated = DecreaseDateByOneMonth(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByXMonths(short Months, ClsDate Date)
    {
        for (short i = 1; i <= Months; i++)
        {
            Date = DecreaseDateByOneMonth(Date);
        }
        return Date;
    }
    public void DecreaseDateByXMonths(short Months)
    {
        ClsDate updated = DecreaseDateByXMonths(Months, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByXDays(short Days, ClsDate Date)
    {
        for (short i = 1; i <= Days; i++)
        {
            Date = DecreaseDateByOneDay(Date);
        }
        return Date;
    }
    public void DecreaseDateByXDays(short Days)
    {
        ClsDate updated = DecreaseDateByXDays(Days, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByOneYear(ClsDate Date)
    {
        Date.Year--;
        return Date;
    }
    public void DecreaseDateByOneYear()
    {
        ClsDate updated = DecreaseDateByOneYear(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByXYears(short Years, ClsDate Date)
    {
        Date.Year -= Years;
        return Date;
    }
    public void DecreaseDateByXYears(short Years)
    {
        ClsDate updated = DecreaseDateByXYears(Years, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByOneDecade(ClsDate Date)
    {
        Date.Year -= 10;
        return Date;
    }
    public void DecreaseDateByOneDecade()
    {
        ClsDate updated = DecreaseDateByOneDecade(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByXDecades(short Decades, ClsDate Date)
    {
        Date.Year -= (short)(Decades * 10);
        return Date;
    }
    public void DecreaseDateByXDecades(short Decades)
    {
        ClsDate updated = DecreaseDateByXDecades(Decades, this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByOneCentury(ClsDate Date)
    {
        Date.Year -= 100;
        return Date;
    }
    public void DecreaseDateByOneCentury()
    {
        ClsDate updated = DecreaseDateByOneCentury(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static ClsDate DecreaseDateByOneMillennium(ClsDate Date)
    {
        Date.Year -= 1000;
        return Date;
    }
    public void DecreaseDateByOneMillennium()
    {
        ClsDate updated = DecreaseDateByOneMillennium(this);
        this.Day = updated.Day;
        this.Month = updated.Month;
        this.Year = updated.Year;
    }
    public static bool IsEndOfWeek(ClsDate Date)
    {
        return DayOfWeekOrder(Date.Day, Date.Month, Date.Year) == 6;
    }
    public bool IsEndOfWeek()
    {
        return IsEndOfWeek(this);
    }
    public static bool IsWeekEnd(ClsDate Date)
    {
        short DayIndex = DayOfWeekOrder(Date.Day, Date.Month, Date.Year);
        return DayIndex == 5 || DayIndex == 6;
    }
    public bool IsWeekEnd()
    {
        return IsWeekEnd(this);
    }
    public static bool IsBusinessDay(ClsDate Date)
    {
        return !IsWeekEnd(Date);
    }
    public bool IsBusinessDay()
    {
        return IsBusinessDay(this);
    }
    public static short DayUntillTheEndOfWeek(ClsDate Date)
    {
        return (short)(6 - DayOfWeekOrder(Date.Day, Date.Month, Date.Year));
    }
    public short DayUntillTheEndOfWeek()
    {
        return DayUntillTheEndOfWeek(this);
    }
    public static short DayUntillTheEndOfMonth(ClsDate Date)
    {
        ClsDate EndOfMonthDate = new ClsDate();
        EndOfMonthDate.Day = NumberOfDaysInAMonth(Date.Month, Date.Year);
        EndOfMonthDate.Month = Date.Month;
        EndOfMonthDate.Year = Date.Year;
        return (short)GetDifferenceInDays(Date, EndOfMonthDate, true);
    }
    public short DayUntillTheEndOfMonth()
    {
        return DayUntillTheEndOfMonth(this);
    }
    public static short DayUntillTheEndOfYear(ClsDate Date)
    {
        ClsDate EndOfYearDate = new ClsDate();
        EndOfYearDate.Day = 31;
        EndOfYearDate.Month = 12;
        EndOfYearDate.Year = Date.Year;
        return (short)GetDifferenceInDays(Date, EndOfYearDate, true);
    }
    public short DayUntillTheEndOfYear()
    {
        return DayUntillTheEndOfYear(this);
    }
    public static short CalculateBusinessDays(ClsDate DateFrom, ClsDate DateTo)
    {
        short Days = 0;
        while (IsDate1BeforeDate2(DateFrom, DateTo))
        {
            if (IsBusinessDay(DateFrom))
                Days++;

            DateFrom = AddOneDay(DateFrom);
        }
        return Days;
    }
    public static int CalculateVacationDays(ClsDate DateFrom, ClsDate DateTo)
    {
        //int Days = 0;
        //while (IsDate1BeforeDate2(DateFrom, DateTo))
        //{
        //    if (IsBusinessDay(DateFrom))
        //        Days++;
        //    DateFrom = AddOneDay(DateFrom);
        //}
        //return Days;
        return CalculateBusinessDays(DateFrom, DateTo);
    }
    public static ClsDate CalculateVacationReturnDays(ClsDate DateFrom, short VacationDays)
    {
        short WeekEndCounter = 0;
        while (IsWeekEnd(DateFrom))
        {
            DateFrom = AddOneDay(DateFrom);
        }
        for (short i = 1; i <= VacationDays + WeekEndCounter; i++)
        {
            if (IsWeekEnd(DateFrom))
                WeekEndCounter++;
            DateFrom = AddOneDay(DateFrom);
        }
        while (IsWeekEnd(DateFrom))
        {
            DateFrom = AddOneDay(DateFrom);
        }
        return DateFrom;
    }
    public enum enDateCompare
    {
        Before = -1,
        Equal = 0,
        After = 1
    }
    public static enDateCompare CompareDates(ClsDate Date1, ClsDate Date2)
    {
        if (IsDate1BeforeDate2(Date1, Date2))
            return enDateCompare.Before;
        if (IsDate1EqualDate2(Date1, Date2))
            return enDateCompare.Equal;
        return enDateCompare.After;
    }
    public enDateCompare CompareDates(ClsDate Date2)
    {
        return CompareDates(this, Date2);
    }
}