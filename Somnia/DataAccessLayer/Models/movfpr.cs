using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti Finanz. Previsti
/// </summary>
[PrimaryKey("mfp_progr", "codditt")]
[Table("movfpr")]
public partial class movfpr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int mfp_progr { get; set; }

    /// <summary>
    /// Cod. lista movim. fin. previsti
    /// </summary>
    public short mfp_codmfpr { get; set; }

    /// <summary>
    /// Conto di costo/ricavo (o in sub altro conto fin) (es. fitti passivi)
    /// </summary>
    public int mfp_conto1 { get; set; }

    /// <summary>
    /// Conto finanziario coinvolto (es. cassa, banca carisp c/c)
    /// </summary>
    public int mfp_conto2 { get; set; }

    /// <summary>
    /// Tipo conto 1(vediti tipi ris. finanz.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mfp_tipris1 { get; set; } = null!;

    /// <summary>
    /// Tipo conto 2(vediti tipi ris. finanz.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mfp_tipris2 { get; set; } = null!;

    /// <summary>
    /// Segno dare/avere rif. al conto 2 (uscita=A, entrata =D)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mfp_darave { get; set; } = null!;

    /// <summary>
    /// Cod. valuta estera
    /// </summary>
    public short mfp_codvalu { get; set; }

    /// <summary>
    /// Cambio applicato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mfp_cambio { get; set; }

    /// <summary>
    /// Importo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mfp_impval { get; set; }

    /// <summary>
    /// Importo in lire o euro
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mfp_importo { get; set; }

    /// <summary>
    /// Mese di decorrenza dell&apos;entrata/uscita (il primo mese in cui si verifica)
    /// </summary>
    public short mfp_mesedec { get; set; }

    /// <summary>
    /// Anno di decorrenza dell&apos;entrata/uscita (il primo anno in cui si verifica)
    /// </summary>
    public short mfp_annodec { get; set; }

    /// <summary>
    /// Giorno del pagamento
    /// </summary>
    public short mfp_giorno { get; set; }

    /// <summary>
    /// Giorni di valuta (+/-) es. + 5 valuta 5 gg dopo
    /// </summary>
    public short mfp_ggvaluta { get; set; }

    /// <summary>
    /// Mesi di periodicità (es. mensile = 1, trim. = 3, ecc.)
    /// </summary>
    public short mfp_mesiper { get; set; }

    /// <summary>
    /// Numero occorrenze del pagamento (es 6anni mensile = 72 rate)
    /// </summary>
    public short mfp_numoccor { get; set; }

    /// <summary>
    /// Tipo pagamento
    /// </summary>
    public short mfp_tippaga { get; set; }

    /// <summary>
    /// Probabilità (combo certo/probabile)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mfp_probab { get; set; } = null!;

    /// <summary>
    /// Descriz.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mfp_descr { get; set; } = null!;

    /// <summary>
    /// Cod. causale contabile associata al mov. finanz.
    /// </summary>
    public short mfp_codcauc { get; set; }

    /// <summary>
    /// Perc. incremento stimato per ogni rata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mfp_perincr { get; set; }

    /// <summary>
    /// Giorni prec. arrivo fattura/doc. contabile
    /// </summary>
    public short mfp_ggprecfat { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    public int mfp_commeca { get; set; }

    /// <summary>
    /// sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mfp_subcommeca { get; set; } = null!;
}
