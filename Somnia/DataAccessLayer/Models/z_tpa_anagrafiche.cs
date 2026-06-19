using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_anagrafiche")]
public partial class z_tpa_anagrafiche
{
    [StringLength(10)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    public int? an_conto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_descr1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_indir { get; set; }

    public double? an_cap { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? an_citta { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? an_prov { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_codfis { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string? an_stato { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_telef { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? an_faxtlx { get; set; }
}
