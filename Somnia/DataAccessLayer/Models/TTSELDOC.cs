using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_tipork", "tt_anno", "tt_serie", "tt_numero", "tt_riga")]
[Table("TTSELDOC")]
public partial class TTSELDOC
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipork { get; set; } = null!;

    [Key]
    public short tt_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tt_serie { get; set; } = null!;

    [Key]
    public int tt_numero { get; set; }

    [Key]
    public int tt_riga { get; set; }

    public int tt_conto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_desconto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_codart { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tt_desart { get; set; }

    public short tt_magaz { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_desmaga { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tt_datord { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? tt_datcons { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tt_flevasdaeva { get; set; } = null!;

    public short tt_annpar { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? tt_alfpar { get; set; }

    public int tt_numpar { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tt_riferim { get; set; }

    [Unicode(false)]
    public string? tt_note { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal tt_prezzo { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_scont1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_scont2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_scont3 { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_valres { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_qtares { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tt_flsel { get; set; } = null!;

    public int tt_commeca { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string tt_subcommeca { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_scont4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_scont5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_scont6 { get; set; }

    /// <summary>
    /// fase (art. gest. a fasi)
    /// </summary>
    public short tt_fase { get; set; }

    /// <summary>
    /// Flag kit (nessuno, anal. sintet, comp.anal, comp.sint)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_flkit { get; set; } = null!;

    /// <summary>
    /// Rif. alla riga del padre-kit
    /// </summary>
    public int tt_ktriga { get; set; }

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_codarfo { get; set; }

    /// <summary>
    /// Data ini. compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tt_datini { get; set; }

    /// <summary>
    /// Data fine compet. econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tt_datfin { get; set; }

    public short tt_codappr { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva01 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva02 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva03 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva04 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva05 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva06 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva07 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva08 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva09 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva10 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva11 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva12 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva13 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva14 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva15 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva16 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva17 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva18 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva19 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva20 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva21 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva22 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva23 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quadaeva24 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant01 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant02 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant03 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant04 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant05 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant06 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant07 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant08 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant09 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant10 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant11 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant12 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant13 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant14 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant15 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant16 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant17 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant18 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant19 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant20 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant21 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant22 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant23 { get; set; }

    /// <summary>
    /// Quantità ordinata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quant24 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva01 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva02 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva03 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva04 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva05 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva06 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva07 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva08 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva09 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva10 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva11 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva12 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva13 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva14 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva15 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva16 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva17 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva18 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva19 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva20 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva21 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva22 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva23 { get; set; }

    /// <summary>
    /// Quantità evasa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quaeva24 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre01 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre02 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre03 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre04 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre05 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre06 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre07 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre08 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre09 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre10 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre11 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre12 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre13 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre14 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre15 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre16 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre17 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre18 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre19 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre20 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre21 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre22 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre23 { get; set; }

    /// <summary>
    /// Quantità prenotata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_quapre24 { get; set; }
}
