using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "mi_datreg", "mi_numreg", "mi_riga")]
[Table("movivafig")]
public partial class movivafig
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Data registrazione PN
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime mi_datreg { get; set; }

    /// <summary>
    /// Numero Registrazione
    /// </summary>
    [Key]
    public int mi_numreg { get; set; }

    /// <summary>
    /// Riga registrazione
    /// </summary>
    [Key]
    public int mi_riga { get; set; }

    /// <summary>
    /// Tipo registro Iva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_tregiva { get; set; } = null!;

    /// <summary>
    /// Num. Registro Iva
    /// </summary>
    public short mi_nregiva { get; set; }

    /// <summary>
    /// Cod. Conto cli/forn
    /// </summary>
    public int mi_conto { get; set; }

    /// <summary>
    /// Cod. causale contabile
    /// </summary>
    public short mi_causale { get; set; }

    /// <summary>
    /// anno iva (per collegamento a tabduri)
    /// </summary>
    public short mi_anno { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mi_datdoc { get; set; }

    /// <summary>
    /// Serie del n. documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mi_alfdoc { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int mi_numdoc { get; set; }

    /// <summary>
    /// Dare/Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_darave { get; set; } = null!;

    /// <summary>
    /// Importo Iva
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mi_importo { get; set; }

    /// <summary>
    /// Codice Iva
    /// </summary>
    public short mi_codiva { get; set; }

    /// <summary>
    /// Aliquota iva
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mi_aliqiva { get; set; }

    /// <summary>
    /// Perc. Indeducibilita&apos;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mi_indetr { get; set; }

    /// <summary>
    /// Imponibile
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mi_imponib { get; set; }

    /// <summary>
    /// Cod. Cliente/fornitore/Sottoconto
    /// </summary>
    public int mi_contocf { get; set; }

    /// <summary>
    /// Tipo Acquisto
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? mi_tipacq { get; set; }

    /// <summary>
    /// Flag per movimento Cee  (M=merci S=servizi) (per intrastat si o no)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_flcee { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (O=operatore P=privato S=servizi C=cessioni  autofattura servizi )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_flrsm1 { get; set; } = null!;

    /// <summary>
    /// Flag per movimento RSM  (N=con addebito di imposta A= senza addebito di imposta S=servizi)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_flrsm2 { get; set; } = null!;

    /// <summary>
    /// Spesometro: se = S il movimento non verrà estratto dallo spesometro, anche se ce ne sarebbero le caratteristiche
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mi_nospes { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? mi_note { get; set; }
}
