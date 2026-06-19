using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_Menu")]
public partial class Z_R_Menu
{
    public int? ID_TABM { get; set; }

    public int? id_menu { get; set; }
}
