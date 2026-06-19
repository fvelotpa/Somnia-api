using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("Z_R_TABMENU")]
public partial class Z_R_TABMENU
{
    [Key]
    public int id_menu { get; set; }

    public string? Descrizione { get; set; }
}
