using System;
namespace InheritanceApplication.cs{
    internal class Shape{
        public void setwidth(int w){
            width = w;

        }
        public void setheight(int h)
        {
            height = h;
        }
        protected int width;
        protected int height;
        }
        class Rectangle : Shape{
        public int getArea()
        {
            return(width * height);

        }
             }
        class RectangleTester{
        static void Main(string[] args){
            Rectangle Rect=new Rectangle();
            Rect.setwidth(5);
            Rect.setheight(7);
            Console.WriteLine("Total area:{0}",Rect.getArea());
            Console.ReadLine();
        }
    }
}
