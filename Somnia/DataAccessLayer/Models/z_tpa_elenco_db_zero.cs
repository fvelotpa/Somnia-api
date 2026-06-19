using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_elenco_db_zero")]
public partial class z_tpa_elenco_db_zero
{
    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? padre { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? figlio { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr { get; set; }

    public double? riga { get; set; }
}
