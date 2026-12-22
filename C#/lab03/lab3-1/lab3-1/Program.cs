using lab3_1;

// tạo đối tượng Car
Car myCar = new Car();

// gán giá trị cho các trường đối tượng
myCar.make = "Toyota";
myCar.model = "MR2";
myCar.color = "black";
myCar.year = 1995;

// hiển thị thông tin
System.Console.WriteLine("Thong tin chi tiet");
System.Console.WriteLine("Make: " + myCar.make);
System.Console.WriteLine("Model: " + myCar.model);
System.Console.WriteLine("Color: " + myCar.color);
System.Console.WriteLine("Year release: " + myCar.year);

// gán các phương thức 
myCar.Start();
myCar.Stop();