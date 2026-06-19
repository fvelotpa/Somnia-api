using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Attività consuntivata CS
/// </summary>
[PrimaryKey("ac_codattc", "codditt")]
[Table("attconsc")]
public partial class attconsc
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) attività consuntivata di commessa
    /// </summary>
    [Key]
    public int ac_codattc { get; set; }

    /// <summary>
    /// Codice id attività prev. di commessa
    /// </summary>
    public int ac_codattp { get; set; }

    /// <summary>
    /// cod. lead
    /// </summary>
    public int ac_codlead { get; set; }

    /// <summary>
    /// Codice id chiamata (anche zero?)
    /// </summary>
    public int ac_codchia { get; set; }

    /// <summary>
    /// N. commessa
    /// </summary>
    public int ac_commeca { get; set; }

    public int ac_codcrac { get; set; }

    public int ac_paprogr { get; set; }

    /// <summary>
    /// data esecuzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_dataesec { get; set; }

    /// <summary>
    /// ora  esec.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ac_oraesec { get; set; }

    /// <summary>
    /// descr. attività (sintetica) (anche in cract..)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ac_oggetto { get; set; } = null!;

    public short ac_codlavo { get; set; }

    /// <summary>
    /// cod. tipo attività
    /// </summary>
    public short ac_codtaco { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ac_codart { get; set; }

    /// <summary>
    /// evade la riga di attprevc a saldo ?  C = no S=Si
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_salcon { get; set; } = null!;

    /// <summary>
    /// operatore incaricato che ha svolto l&apos;operazione (organig, della ditta), 1 solo, da cui , poi, codcope
    /// </summary>
    public int ac_opinc { get; set; }

    /// <summary>
    /// cod. centro di costo CA
    /// </summary>
    public short ac_codcena { get; set; }

    public int ac_contoca { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string ac_codcfam { get; set; } = null!;

    /// <summary>
    /// persona del lead
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ac_persona { get; set; }

    /// <summary>
    /// luogo app.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ac_luogo { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ac_note { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ac_tiporiga { get; set; } = null!;

    /// <summary>
    /// un. misura MO
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ac_unmis { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ac_quant { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal? ac_prezzo { get; set; }

    [Column(TypeName = "money")]
    public decimal? ac_valore { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ac_tipoadde { get; set; } = null!;

    /// <summary>
    /// un. misura fatturazione MO
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ac_unmisfa { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ac_quantfa { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal? ac_prezzofa { get; set; }

    [Column(TypeName = "money")]
    public decimal? ac_valorefa { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ac_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ac_opnome { get; set; }

    /// <summary>
    /// campo libero stringa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ac_libstr1 { get; set; }

    /// <summary>
    /// campo libero intero
    /// </summary>
    public short ac_libint1 { get; set; }

    /// <summary>
    /// fatturato con BSCSFICH ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_fatturato { get; set; } = null!;

    /// <summary>
    /// Cod. tipo chiamata (-&gt;tabtchi) &apos;  da rel 13 in poi
    /// </summary>
    public short ac_codtchi { get; set; }

    /// <summary>
    /// numero id. prepagato
    /// </summary>
    public int ac_idprepag { get; set; }

    /// <summary>
    /// Tipo Documento fatturato con BSCSFICH
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_mmtipork { get; set; } = null!;

    /// <summary>
    /// Anno fatturato con BSCSFICH
    /// </summary>
    public short ac_mmanno { get; set; }

    /// <summary>
    /// Serie documento fatturato con BSCSFICH
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ac_mmserie { get; set; } = null!;

    /// <summary>
    /// Numero documentofatturato con BSCSFICH
    /// </summary>
    public int ac_mmnumdoc { get; set; }

    /// <summary>
    /// operatore incaricato 1 (organig, della ditta) in supporto di ac_opinc
    /// </summary>
    public int ac_opinc1 { get; set; }

    /// <summary>
    /// operatore incaricato 2 (organig, della ditta) in supporto di ac_opinc
    /// </summary>
    public int ac_opinc2 { get; set; }

    /// <summary>
    /// operatore incaricato 3 (organig, della ditta) in supporto di ac_opinc
    /// </summary>
    public int ac_opinc3 { get; set; }

    /// <summary>
    /// operatore incaricato 4 (organig, della ditta) in supporto di ac_opinc
    /// </summary>
    public int ac_opinc4 { get; set; }

    /// <summary>
    /// operatore incaricato 5 (organig, della ditta) in supporto di ac_opinc
    /// </summary>
    public int ac_opinc5 { get; set; }

    /// <summary>
    /// operatore incaricato 6 (organig, della ditta) in supporto di ac_opinc
    /// </summary>
    public int ac_opinc6 { get; set; }

    /// <summary>
    /// operatore incaricato 7 (organig, della ditta) in supporto di ac_opinc
    /// </summary>
    public int ac_opinc7 { get; set; }

    /// <summary>
    /// operatore incaricato 8 (organig, della ditta) in supporto di ac_opinc
    /// </summary>
    public int ac_opinc8 { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    public int ac_ivmid { get; set; }

    /// <summary>
    /// Status per fatturazione (N= non fatturare, S= da fatturare, I=in attesa di informazioni, A= da analizzare)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ac_statusfatt { get; set; } = null!;

    /// <summary>
    /// Note per status fatturazione
    /// </summary>
    [Unicode(false)]
    public string? ac_notefatt { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int ac_codleaddest { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ac_subcommeca { get; set; } = null!;
}
