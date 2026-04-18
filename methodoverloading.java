import java.util.Scanner;
class Overloading {
    
    public int add(int a, int b) {
        return a + b;
    }
    public double add(double a1, double b1, double c1) {
        return a1 + b1 + c1;
    }
}
public class methodoverloading
{ 
    
    public static void main(String[] args) 
    {
        Scanner scanner = new Scanner(System.in);
        Overloading ov = new Overloading();
        System.out.println("enter two numbers (whole numbers for this test)");
        int a = scanner.nextInt(); 
        int b = scanner.nextInt();
        System.out.println("==============================");
        System.out.println("this is two paramter method");
        System.out.println(ov.add(a, b));
        System.out.println("enter three decimal or normal value");
        double a1 = scanner.nextDouble(); 
        double b1 = scanner.nextDouble();
        double c1 = scanner.nextDouble();
        System.out.println("this is double with three paramter method");
        System.out.println(ov.add(a1, b1, c1));
        scanner.close(); 
    }
}