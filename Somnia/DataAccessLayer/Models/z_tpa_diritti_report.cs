using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("utente", "cod_report", "stato")]
[Table("z_tpa_diritti_report")]
public partial class z_tpa_diritti_report
{
    [Key]
    [StringLength(30)]
    [Unicode(false)]
    public string utente { get; set; } = null!;

    [Key]
    public double cod_report { get; set; }

    [Key]
    public int stato { get; set; }

    public int? pers1 { get; set; }
}
