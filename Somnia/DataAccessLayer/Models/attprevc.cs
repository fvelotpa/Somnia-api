using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Attività prevista CS
/// </summary>
[PrimaryKey("ap_codattp", "codditt")]
[Table("attprevc")]
[Index("ap_confermato", "ap_dataprev", Name = "IX_attprevc_key2")]
public partial class attprevc
{
    /// <summary>
    /// cod ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod (id) attività prevista di commessa
    /// </summary>
    [Key]
    public int ap_codattp { get; set; }

    /// <summary>
    /// cod. lead
    /// </summary>
    public int ap_codlead { get; set; }

    /// <summary>
    /// Codice id chiamata (anche zero?)
    /// </summary>
    public int ap_codchia { get; set; }

    /// <summary>
    /// n. commessa
    /// </summary>
    public int ap_commeca { get; set; }

    public int ap_codcrac { get; set; }

    /// <summary>
    /// data prevista esecuzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ap_dataprev { get; set; }

    /// <summary>
    /// ora prevista esec.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_oraprev { get; set; }

    /// <summary>
    /// descr. attività (sintetica) (anche in cract..)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ap_oggetto { get; set; } = null!;

    public short ap_codlavo { get; set; }

    /// <summary>
    /// cod. tipo attività
    /// </summary>
    public short ap_codtaco { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ap_codart { get; set; }

    /// <summary>
    /// evaso C = no S=Si
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ap_flevas { get; set; } = null!;

    /// <summary>
    /// operatore incaricato (organig, della ditta) da cui , poi, codcope
    /// </summary>
    public int ap_opinc { get; set; }

    /// <summary>
    /// cod. centro di costo CA
    /// </summary>
    public short ap_codcena { get; set; }

    public int ap_contoca { get; set; }

    [StringLength(4)]
    [Unicode(false)]
    public string ap_codcfam { get; set; } = null!;

    /// <summary>
    /// persona del lead
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? ap_persona { get; set; }

    /// <summary>
    /// luogo app.
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ap_luogo { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ap_note { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ap_tiporiga { get; set; } = null!;

    /// <summary>
    /// un. misura manod.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ap_unmis { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_quant { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal? ap_prezzo { get; set; }

    [Column(TypeName = "money")]
    public decimal? ap_valore { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ap_tipoadde { get; set; } = null!;

    /// <summary>
    /// un. misura fatturazione manod.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string ap_unmisfa { get; set; } = null!;

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_quantfa { get; set; }

    [Column(TypeName = "decimal(24, 6)")]
    public decimal? ap_prezzofa { get; set; }

    [Column(TypeName = "money")]
    public decimal? ap_valorefa { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ap_ultagg { get; set; }

    /// <summary>
    /// Nome op. ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ap_opnome { get; set; }

    /// <summary>
    /// campo libero stringa
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? ap_libstr1 { get; set; }

    /// <summary>
    /// campo libero intero
    /// </summary>
    public short ap_libint1 { get; set; }

    /// <summary>
    /// numero sequenza nel giro della giornata (per quel tecnico)
    /// </summary>
    public short ap_seqgiro { get; set; }

    /// <summary>
    /// offerta confermata S / N E=emessa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ap_conferm { get; set; } = null!;

    /// <summary>
    /// Cod. tipo chiamata (-&gt;tabtchi) &apos;  da rel 13 in poi
    /// </summary>
    public short ap_codtchi { get; set; }

    /// <summary>
    /// numero id. prepagato
    /// </summary>
    public int ap_idprepag { get; set; }

    /// <summary>
    /// Confermato S/N se non confermata l&apos;attività non è esecutiva/da eseguire
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ap_confermato { get; set; } = null!;

    /// <summary>
    /// operatore incaricato 1 (organig, della ditta) in supporto di ap_opinc
    /// </summary>
    public int ap_opinc1 { get; set; }

    /// <summary>
    /// operatore incaricato 2 (organig, della ditta) in supporto di ap_opinc
    /// </summary>
    public int ap_opinc2 { get; set; }

    /// <summary>
    /// operatore incaricato 3 (organig, della ditta) in supporto di ap_opinc
    /// </summary>
    public int ap_opinc3 { get; set; }

    /// <summary>
    /// operatore incaricato 4 (organig, della ditta) in supporto di ap_opinc
    /// </summary>
    public int ap_opinc4 { get; set; }

    /// <summary>
    /// operatore incaricato 5 (organig, della ditta) in supporto di ap_opinc
    /// </summary>
    public int ap_opinc5 { get; set; }

    /// <summary>
    /// operatore incaricato 6 (organig, della ditta) in supporto di ap_opinc
    /// </summary>
    public int ap_opinc6 { get; set; }

    /// <summary>
    /// operatore incaricato 7 (organig, della ditta) in supporto di ap_opinc
    /// </summary>
    public int ap_opinc7 { get; set; }

    /// <summary>
    /// operatore incaricato 8 (organig, della ditta) in supporto di ap_opinc
    /// </summary>
    public int ap_opinc8 { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    public int ap_ivmid { get; set; }

    /// <summary>
    /// Indica se emettere il promemoria dell&apos;attività (&apos;S&apos;,&apos;N&apos;)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ap_promem { get; set; } = null!;

    /// <summary>
    /// Indica il numero di minuti prima della data/ora prevista per emettere il promemoria
    /// </summary>
    public int ap_promin { get; set; }

    /// <summary>
    /// Codice destinazione diversa lead (diverso da 0 se attivata l&apos;opzione per gestire le destinazioni diverse sui leads)
    /// </summary>
    public int ap_codleaddest { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string ap_subcommeca { get; set; } = null!;

    /// <summary>
    /// ora prevista fine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ap_orafine { get; set; }

    /// <summary>
    /// Codice centro assistenza (anagra)
    /// </summary>
    public int ap_cenass { get; set; }

    /// <summary>
    /// Destinazione centro assistenza (destdiv di anagra)
    /// </summary>
    public int ap_cenassdest { get; set; }
}
