using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_CLASSI")]
public partial class Z_R_CLASSI
{
    public int classe { get; set; }

    public string? Descrizione { get; set; }
}
