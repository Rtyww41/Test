using System.Collections;
using System.Collections.Generic;

namespace Test_1125.Models;

public class User
{
    public int Id { get; set; }
    public string UserName  { get; set; }
    public int RoleId { get; set; }
    public Role Role { get; set; } = null;
}



