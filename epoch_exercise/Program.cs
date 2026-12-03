/* int timestamp = 98765656;
int secsPerDay = 24 * 60 * 60;
int secsPerYear = secsPerDay * 365;
/*
int years = timestamp/secsPerYear;
int remainder = timestamp - years*secsPerYear;
int days = remainder/secsPerDay; */
// Console.WriteLine("We are " + years + " years and " + days + " days from startdate");
/*
long secsSinceNY = (7 * 30 + 15) * 24 * 60 * 60;
long secsPerMonth = secsPerDay * 30;

long yearsNY = secsSinceNY/secsPerYear;
long SinceNY = secsSinceNY - yearsNY * secsPerYear;

long monthsSinceNY = SinceNY/secsPerMonth;
long daysSinceNY = (SinceNY - monthsSinceNY * secsPerMonth)/secsPerDay;
Console.WriteLine("It has been " + monthsSinceNY + " months and " + daysSinceNY + " days since new years");
if (monthsSinceNY == 11 && daysSinceNY == 23) {
    Console.WriteLine("It is Christmas");
} else {
    long monthsLeft = 11 - monthsSinceNY;
    long daysLeft = 23 - daysSinceNY;
Console.WriteLine("It is christmas in " + monthsLeft + " months and " + daysLeft + " days");
}
*/