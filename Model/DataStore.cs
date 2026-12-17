using System.Collections.ObjectModel;
namespace КоршиковТПБАИ2401Лаба1.Model;
public class DataStore {
 public ObservableCollection<Role> Roles {get;}=new(){new(){Id=1,NameRole="Директор"},new(){Id=2,NameRole="Бухгалтер"},new(){Id=3,NameRole="Менеджер"}};
 public ObservableCollection<Person> People {get;}=new(){new(){Id=1,RoleId=1,FirstName="Иван",LastName="Иванов",Birthday=new(1980,2,28)},new(){Id=2,RoleId=2,FirstName="Петр",LastName="Петров",Birthday=new(1981,3,20)},new(){Id=3,RoleId=3,FirstName="Виктор",LastName="Викторов",Birthday=new(1982,4,15)},new(){Id=4,RoleId=3,FirstName="Сидор",LastName="Сидоров",Birthday=new(1983,5,10)}};
}