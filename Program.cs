using user_management;

int option;

Console.WriteLine("[1] add user");

Console.WriteLine("[2] view user");

Console.WriteLine("[3] edit user");

Console.WriteLine("[4] delete user");

Console.WriteLine("[5] exit");

Console.Write("choose an option!");
int.TryParse(Console.ReadLine(), out option);

while(int.TryParse(Console.ReadLine(), out option))
{
  


switch(option)
{
    case 1:
        Environment.Exit(0);
        break;

    case 2:
        Environment.Exit(0);
        break;
    case 3:
        Environment.Exit(0);
        break;
    case 4:
        Environment.Exit(0);
        break;

    case 5:
        Environment.Exit(0);
        break;
    default:
        Console.WriteLine("esti prost mai incearca o data");
        break;
    
    }
}