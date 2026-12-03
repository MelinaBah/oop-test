public class Timing {
    double x;
    double y;
    static int count;

    public Timing(double xValue, double yValue) {
        x = xValue;
        y = yValue;
    }
    public static double Fun(double xValue,double yValue) {
        count++;
        if (yValue <= 1) {
            return xValue;
        } else {
            double biggerThanOne = Fun(xValue, (yValue-1))*Fun(xValue, (yValue-1));
            return biggerThanOne;
        }
    }
    static void Main(string[] args) {
        double x = 1.0000001;
        double y = 1;
        for (y = 1; y <= 32; y++) {
            Timing Data = new Timing(x, y);
            Console.WriteLine(count);
        }
    }
}
            