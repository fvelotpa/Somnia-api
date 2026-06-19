using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_R_TabPWC700")]
public partial class Z_R_TabPWC700
{
    [StringLength(60)]
    public string? CodKit { get; set; }

    [Column("Tav#")]
    [StringLength(60)]
    public string? Tav_ { get; set; }

    [StringLength(20)]
    public string? CodArt { get; set; }

    [StringLength(5)]
    public string? Pos { get; set; }

    [StringLength(255)]
    public string? Descrizione { get; set; }
}
