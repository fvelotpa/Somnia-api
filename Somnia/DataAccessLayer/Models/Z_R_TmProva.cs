using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_TmProva")]
public partial class Z_R_TmProva
{
    [StringLength(20)]
    public string? Menu_Name { get; set; }

    [StringLength(20)]
    public string? Menu_Id { get; set; }

    [StringLength(10)]
    public string? Programma { get; set; }
}
