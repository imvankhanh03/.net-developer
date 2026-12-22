using lab3_2;

// tạo đối tượng contact với constructor ko tham số 
Contact ct1 = new Contact();

// gán giá trị cho ct1
ct1.Id = 6;
ct1.FirstName = "Nguyen Van";
ct1.LastName = "A";
ct1.Address = "Ha Noi";
ct1.Phone = "0912345678";
ct1.Email = "nguyen@gmail.com";


// tạo đối tượng Contact có tham số 
Contact ct2 = new Contact(5, "Nguyen Van", "B", "Hai Phong", "0991234567", "b@gmail.com");

// hiển thị ct1 và ct2
ct1.Display();
ct2.Display();