using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Informazioni sul tipo movimento di ordine
/// </summary>
[PrimaryKey("codditt", "ko_codart", "ko_magaz", "ko_datcons", "ko_tipork", "ko_serie", "ko_numord", "ko_riga", "ko_anno", "ko_ubicaz", "ko_commeca")]
[Table("keyord")]
[Index("ko_numord", "ko_anno", "ko_serie", "ko_tipork", "ko_riga", "codditt", Name = "keyord_keyfun")]
public partial class keyord
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. Conto
    /// </summary>
    public int ko_conto { get; set; }

    /// <summary>
    /// Cod. Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string ko_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Magazzino
    /// </summary>
    [Key]
    public short ko_magaz { get; set; }

    /// <summary>
    /// Data consegna
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime ko_datcons { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ko_tipork { get; set; } = null!;

    /// <summary>
    /// Serie numeraz. documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string ko_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int ko_numord { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    public int ko_riga { get; set; }

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ko_anno { get; set; }

    /// <summary>
    /// Commessa (prod.)
    /// </summary>
    public int ko_commen { get; set; }

    /// <summary>
    /// Agg. Impegnato
    /// </summary>
    public short ko_impeg { get; set; }

    /// <summary>
    /// Agg. Ordinato
    /// </summary>
    public short ko_ordin { get; set; }

    /// <summary>
    /// Numero lotto
    /// </summary>
    public int ko_lotto { get; set; }

    /// <summary>
    /// id. fase (pulito)
    /// </summary>
    public short ko_fase { get; set; }

    /// <summary>
    /// ubic. dinamica (pulito)
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string ko_ubicaz { get; set; } = null!;

    /// <summary>
    /// Commessa c.a. (compilata da movmag solo se articolo gestito a commessa a ord/imp/magaz)
    /// </summary>
    public int ko_commecap { get; set; }

    /// <summary>
    /// Numero lotto (usato per aggiornamento progressivi)
    /// </summary>
    public int ko_lottop { get; set; }

    /// <summary>
    /// Commessa c.a. (compilata da movmag anche se articolo non gestito a commessa)
    /// </summary>
    [Key]
    public int ko_commeca { get; set; }

    /// <summary>
    /// Sottocommessa di c.a.
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ko_subcommeca { get; set; } = null!;

    /// <summary>
    /// 1 sulla riga con ko_magaz = mo_magaz, 2 dove ko_magaz = mo_magaz2
    /// </summary>
    public int ko_rigaid { get; set; }

    [ForeignKey("ko_numord, ko_anno, ko_serie, ko_tipork, ko_riga, codditt")]
    [InverseProperty("keyords")]
    public virtual movord movord { get; set; } = null!;

    [ForeignKey("ko_magaz, codditt")]
    [InverseProperty("keyords")]
    public virtual tabmaga tabmaga { get; set; } = null!;
}
