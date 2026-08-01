namespace FirstApi.Models;

public class UserRequest
{
    public string Name { get; set; } = "";
    public AdditionRequest Addition { get; set; } = new();
}

public class AdditionRequest
{
    public int A {get; set;} = 0;
    public int B {get; set;} = 0;

}