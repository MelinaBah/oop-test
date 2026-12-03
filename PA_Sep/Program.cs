//i understand "largest negative value" to be the most negative number

int[] numbers = [-34,-4,-67,24,56,-69,-4,8,-9,-10];
int min = numbers[0]; // will get element at position 0 of numbers array
int min_i = 0; //this will be used for printing 

for (int i=0 ; i<numbers.Length ; i++) { 
    int compareNumbers = numbers[i]; //int is set to be value of element in position i in array
    if (compareNumbers < min) { 
        min = compareNumbers; 
        min_i = i; 
    }
}
Console.WriteLine("Largest negative value is " + numbers[min_i]+" at position " + min_i + " in array.");




        