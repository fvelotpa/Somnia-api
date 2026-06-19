using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Flussi finanziari
/// </summary>
[PrimaryKey("fl_progr", "codditt")]
[Table("flussi")]
public partial class flussi
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// num. progressivo
    /// </summary>
    [Key]
    public int fl_progr { get; set; }

    /// <summary>
    /// id. num di elaborazione
    /// </summary>
    public short fl_codelab { get; set; }

    /// <summary>
    /// Origine del record
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fl_origine { get; set; } = null!;

    /// <summary>
    /// Sotto origine
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fl_suborigine { get; set; } = null!;

    /// <summary>
    /// tipo di risorsa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fl_tipris { get; set; } = null!;

    /// <summary>
    /// dare/avere (dare=entrata)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fl_darave { get; set; } = null!;

    /// <summary>
    /// Conto (banca, ecc.)
    /// </summary>
    public int fl_conto { get; set; }

    /// <summary>
    /// Importo in lire
    /// </summary>
    [Column(TypeName = "money")]
    public decimal fl_importo { get; set; }

    /// <summary>
    /// Imp. in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal fl_impval { get; set; }

    /// <summary>
    /// Cod. valuta
    /// </summary>
    public short fl_codvalu { get; set; }

    /// <summary>
    /// Cambio applicato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal fl_cambio { get; set; }

    /// <summary>
    /// cod. causale di contab
    /// </summary>
    public short fl_codcauc { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? fl_descr { get; set; }

    /// <summary>
    /// descr. causale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? fl_descauc { get; set; }

    /// <summary>
    /// data mov. prevista
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? fl_datmovprev { get; set; }

    /// <summary>
    /// data mov. programmata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? fl_datmovprogr { get; set; }

    /// <summary>
    /// data mov. prevista
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? fl_datvalprev { get; set; }

    /// <summary>
    /// data mov. programmata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? fl_datvalprogr { get; set; }

    /// <summary>
    /// progressivo collegato
    /// </summary>
    public int fl_progrcoll { get; set; }

    /// <summary>
    /// cod. conto di controp.
    /// </summary>
    public int fl_controp { get; set; }

    /// <summary>
    /// Probabilità (Certo/probabile)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fl_probab { get; set; } = null!;

    /// <summary>
    /// Tipo pagamento
    /// </summary>
    public short fl_tippaga { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    public int fl_commeca { get; set; }

    /// <summary>
    /// sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string fl_subcommeca { get; set; } = null!;
}
