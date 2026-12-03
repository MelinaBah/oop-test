
double discriminant(double a, double b, double c) {
    double d = b*b-4*a*c;
    return d;
}

double[] calcRoots (double a, double b, double c) {
    double[] roots = new double [2];
    
    double d = discriminant(a,b,c);
    Console.WriteLine("The discriminant is " +d);
    roots[0] = (-b - Math.Sqrt(d))/2*a;
    roots[1]= (-b + Math.Sqrt(d))/2*a;
    return roots;
}
double[] roots = calcRoots(1,0,-9);

Console.WriteLine("The roots are " + roots[0] +" and " + roots[1]);

Console.WriteLine($$"""
    The
    roots are {roots[0]} and {roots[1]}

    """);
