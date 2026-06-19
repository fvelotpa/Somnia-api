using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("dd_coddb", "dd_riga", "codditt")]
[Table("cicli_temp")]
public partial class cicli_temp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    public short dd_codrepa { get; set; }

    public short dd_codcent { get; set; }

    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string dd_coddb { get; set; } = null!;

    [Key]
    public double dd_riga { get; set; }

    public short dd_fase { get; set; }

    public int dd_codlavo { get; set; }

    public double dd_temptra { get; set; }

    public double dd_tempatt { get; set; }

    public double dd_tempese { get; set; }

    public double dd_indfraz { get; set; }

    public double dd_indsovr { get; set; }

    public short dd_livrecu { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dd_disegno { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dd_dtinval { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime dd_dtfival { get; set; }

    public double dd_tempattmo { get; set; }

    public double dd_tempesemo { get; set; }

    [Column(TypeName = "text")]
    public string? dd_note { get; set; }

    public int dd_commeca { get; set; }

    [StringLength(18)]
    [Unicode(false)]
    public string dd_filtart { get; set; } = null!;

    [StringLength(18)]
    [Unicode(false)]
    public string dd_filtart2 { get; set; } = null!;

    public int? dd_coclie { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string dd_relazsuc { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string dd_terzista { get; set; } = null!;

    [Column(TypeName = "money")]
    public decimal dd_costopz { get; set; }

    public int? dd_codterz { get; set; }

    public int dd_lottoin { get; set; }

    public int dd_lottofi { get; set; }

    public double dd_perqta { get; set; }

    public short dd_unlav { get; set; }

    public short dd_magcent { get; set; }

    public short dd_magtran { get; set; }

    public int dd_fvallegame { get; set; }

    public int dd_fdesnote { get; set; }

    public int dd_ftempatt { get; set; }

    public int dd_ftempese { get; set; }
}
