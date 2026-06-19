using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "sc_conto", "sc_annpar", "sc_alfpar", "sc_numpar", "sc_integr", "codditt")]
[Table("DASTORN")]
public partial class DASTORN
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int sc_conto { get; set; }

    [Key]
    public int sc_annpar { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string sc_alfpar { get; set; } = null!;

    [Key]
    public int sc_numpar { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string sc_integr { get; set; } = null!;
}
