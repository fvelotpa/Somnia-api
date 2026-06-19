using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "mm_tipork", "mm_anno", "mm_serie", "mm_numdoc", "mm_riga", "mm_codtagl", "mm_tiporkddt", "mm_annoddt", "mm_serieddt", "mm_numdocddt")]
[Table("TTFEMOVMAG")]
public partial class TTFEMOVMAG
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mm_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    [Key]
    public int mm_numdoc { get; set; }

    /// <summary>
    /// 2.2.1.1   &lt;NumeroLinea&gt;
    /// </summary>
    [Key]
    public int mm_riga { get; set; }

    /// <summary>
    /// 2.2.1.2   &lt;TipoCessionePrestazione&gt;
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? mm_tipopr { get; set; }

    /// <summary>
    /// 2.2.1.3.1   &lt;CodiceTipo&gt; fisso &apos;COD_BUS&apos;
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? mm_codarttipo { get; set; }

    /// <summary>
    /// 2.2.1.3.2   &lt;CodiceValore&gt; mm_codart + &apos;.&apos; + mm_fase (solo se la lunghezza non supera 35 caratteri) altrimenti in  2.2.1.16   &lt;AltriDatiGestionali&gt;
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? mm_codart { get; set; }

    /// <summary>
    /// 2.2.1.4   &lt;Descrizione&gt;
    /// </summary>
    [StringLength(1000)]
    [Unicode(false)]
    public string? mm_desart { get; set; }

    /// <summary>
    /// 2.2.1.5   &lt;Quantita&gt;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_quant { get; set; }

    /// <summary>
    /// 2.2.1.6   &lt;UnitaMisura&gt;
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? mm_unmis { get; set; }

    /// <summary>
    /// 2.2.1.7   &lt;DataInizioPeriodo&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mm_datini { get; set; }

    /// <summary>
    /// 2.2.1.8   &lt;DataFinePeriodo&gt;
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mm_datfin { get; set; }

    /// <summary>
    /// 2.2.1.9   &lt;PrezzoUnitario&gt;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_przun { get; set; }

    /// <summary>
    /// 2.2.1.11   &lt;PrezzoTotale&gt;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_prztot { get; set; }

    /// <summary>
    /// 2.2.1.12   &lt;AliquotaIVA&gt;
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_aliq { get; set; }

    /// <summary>
    /// 2.2.1.13   &lt;Ritenuta&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? mm_ritenut { get; set; }

    /// <summary>
    /// 2.2.1.14   &lt;Natura&gt;
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? mm_natura { get; set; }

    /// <summary>
    /// 2.2.1.15   &lt;RiferimentoAmministrazione&gt;
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? mm_riferim { get; set; }

    /// <summary>
    /// Codice articolo Business (movmag.mm_codart, per inserimento manuale)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mm_codartbus { get; set; }

    /// <summary>
    /// Codice Iva Business (movmag.mm_codiva, per inserimento manuale)
    /// </summary>
    public short mm_codivabus { get; set; }

    /// <summary>
    /// Cod. Contropartita vend/acq. Business (movmag.mm_controp, per inserimento manuale)
    /// </summary>
    public short mm_contropbus { get; set; }

    /// <summary>
    /// Fase Business (movmag.mm_fase, per inserimento manuale)
    /// </summary>
    public short mm_fasebus { get; set; }

    /// <summary>
    /// Numero riga di Business (movmag.mm_riga)
    /// </summary>
    public int? mm_rigabus { get; set; }

    /// <summary>
    /// Codice taglia per articoli a taglie e colori
    /// </summary>
    [Key]
    public short mm_codtagl { get; set; }

    /// <summary>
    /// Tipo documento ddt (per fatture differite)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mm_tiporkddt { get; set; } = null!;

    /// <summary>
    /// Anno ddt (per fatture differite)
    /// </summary>
    [Key]
    public short mm_annoddt { get; set; }

    /// <summary>
    /// Serie ddt (per fatture differite)
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mm_serieddt { get; set; } = null!;

    /// <summary>
    /// Num. documento ddt (per fatture differite)
    /// </summary>
    [Key]
    public int mm_numdocddt { get; set; }

    /// <summary>
    /// Sottoconto (anagra.an_conto)
    /// </summary>
    public int mm_sottcbus { get; set; }

    /// <summary>
    /// 2.2.2 Importo (per fatture semplificate)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_importo { get; set; }

    /// <summary>
    /// 2.2.3.1 Imposta (per fatture semplificate)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_imposta { get; set; }

    /// <summary>
    /// 2.2.5 RiferimentoNormativo (per fatture semplificate)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? mm_rifnorm { get; set; }

    /// <summary>
    /// Codice nomenclatura combinata
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string? mm_codnomc { get; set; }

    /// <summary>
    /// Tipo merce monofase
    /// </summary>
    public short mm_tipomerce1 { get; set; }

    /// <summary>
    /// Aliquota monofase
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_aliqmonof1 { get; set; }

    /// <summary>
    /// Imponibile monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_impmonof1 { get; set; }

    /// <summary>
    /// Imposta monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_ivamonof1 { get; set; }

    /// <summary>
    /// Nota SM
    /// </summary>
    [StringLength(200)]
    [Unicode(false)]
    public string? mm_notasm1 { get; set; }

    /// <summary>
    /// Tipo merce monofase
    /// </summary>
    public short mm_tipomerce2 { get; set; }

    /// <summary>
    /// Aliquota monofase
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_aliqmonof2 { get; set; }

    /// <summary>
    /// Imponibile monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_impmonof2 { get; set; }

    /// <summary>
    /// Imposta monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_ivamonof2 { get; set; }

    /// <summary>
    /// Nota SM
    /// </summary>
    [StringLength(200)]
    [Unicode(false)]
    public string? mm_notasm2 { get; set; }

    /// <summary>
    /// Tipo merce monofase
    /// </summary>
    public short mm_tipomerce3 { get; set; }

    /// <summary>
    /// Aliquota monofase
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_aliqmonof3 { get; set; }

    /// <summary>
    /// Imponibile monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_impmonof3 { get; set; }

    /// <summary>
    /// Imposta monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_ivamonof3 { get; set; }

    /// <summary>
    /// Nota SM
    /// </summary>
    [StringLength(200)]
    [Unicode(false)]
    public string? mm_notasm3 { get; set; }

    /// <summary>
    /// Tipo merce monofase
    /// </summary>
    public short mm_tipomerce4 { get; set; }

    /// <summary>
    /// Aliquota monofase
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mm_aliqmonof4 { get; set; }

    /// <summary>
    /// Imponibile monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_impmonof4 { get; set; }

    /// <summary>
    /// Imposta monofase
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mm_ivamonof4 { get; set; }

    /// <summary>
    /// Nota SM
    /// </summary>
    [StringLength(200)]
    [Unicode(false)]
    public string? mm_notasm4 { get; set; }

    /// <summary>
    /// Numero linea sul file XML importato
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mm_numlineaimp { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? mm_telaio { get; set; }
}
