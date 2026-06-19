using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_anomalie_premrp_01")]
public partial class z_tpa_anomalie_premrp_01
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(25)]
    [Unicode(false)]
    public string? codart { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? motivazione { get; set; }
}
