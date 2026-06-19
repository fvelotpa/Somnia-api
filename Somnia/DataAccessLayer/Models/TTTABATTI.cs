using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "tb_codatti", "tb_anno")]
[Table("TTTABATTI")]
public partial class TTTABATTI
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice attività Iva
    /// </summary>
    [Key]
    public short tb_codatti { get; set; }

    /// <summary>
    /// anno iva
    /// </summary>
    [Key]
    public short tb_anno { get; set; }

    /// <summary>
    /// Descrizione Attività Iva
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? tb_desatti { get; set; }

    /// <summary>
    /// Ventilazione corrispettivi (Si No sPeciale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ventilcorr { get; set; } = null!;

    /// <summary>
    /// Regime Agricolo (S/N/Bovini/Assoc.agr./Coop.agric/aGriturismo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_agric { get; set; } = null!;

    /// <summary>
    /// Reg. art 74 Ter
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_74ter { get; set; } = null!;

    /// <summary>
    /// Aliquota 74 ter
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliq74ter { get; set; }

    /// <summary>
    /// Aliquota iva non ded per op. esenti (pro-rata)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqesen { get; set; }

    /// <summary>
    /// Liquidazione Mensile/Trimestrale/Annuale/Non sogg
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_atmentri { get; set; } = null!;

    /// <summary>
    /// Cod. istat dell&apos;attività
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string? tb_acodista { get; set; }

    /// <summary>
    /// Data inizio attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtinat { get; set; }

    /// <summary>
    /// Data fine attività
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtfiat { get; set; }

    /// <summary>
    /// Attività stagionale S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_stagion { get; set; } = null!;

    /// <summary>
    /// Attività mista S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mista { get; set; } = null!;

    /// <summary>
    /// Magg. per interessi S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_maggint { get; set; } = null!;

    /// <summary>
    /// Iva agricola semplificata S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_agricsem { get; set; } = null!;

    /// <summary>
    /// Soggetto a pro-rata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_prorata { get; set; } = null!;

    /// <summary>
    /// Aliquota iva non ded per op. esenti (pro-rata) anno precedente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tb_aliqesenap { get; set; }

    /// <summary>
    /// rilancio dichiarazione iva (intercalari)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_rilandiv { get; set; }

    /// <summary>
    /// Regime speciale editoria forfettaria S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_editforf { get; set; } = null!;

    /// <summary>
    /// Beni usati ( No, Analitico, Globale, Forfettario, aSta, Totale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_beniusat { get; set; } = null!;

    /// <summary>
    /// Autotrasportatore
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_regautotr { get; set; } = null!;

    /// <summary>
    /// Esercenti impianti carburanti
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_carbur { get; set; } = null!;

    /// <summary>
    /// Odontotecnici
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_odont { get; set; } = null!;

    /// <summary>
    /// Intrattenimento S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_intratt { get; set; } = null!;

    /// <summary>
    /// Subfornitura S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_subforn { get; set; } = null!;

    /// <summary>
    /// Regime spettacoli 74quater
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_spettac { get; set; } = null!;

    /// <summary>
    /// Regime oro L. 17/1/2000
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_oro { get; set; } = null!;

    /// <summary>
    /// Se inizio attività speciali : volume d&apos;affari presunto (mod.AA7/9)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_volaffpre { get; set; }

    /// <summary>
    /// Codice del bene usato da proporre in inserimento registrazioni CG (gestito solo con tb_beniusat &lt;&gt; &apos;N&apos;)
    /// </summary>
    public int tb_codusatdef { get; set; }

    /// <summary>
    /// Data fine validità Aliquota 74 ter scaglione 2
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfinaliq742 { get; set; }

    /// <summary>
    /// Aliquota 74 ter scaglione 2 (NON USATO)
    /// </summary>
    public short tb_aliq74ter2 { get; set; }

    /// <summary>
    /// Data fine validitàAliquota 74 ter scaglione 3
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_datfinaliq743 { get; set; }

    /// <summary>
    /// Aliquota 74 ter scaglione 3 (NON USATO)
    /// </summary>
    public short tb_aliq74ter3 { get; set; }
}
