using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("fd_codchia", "fd_codattc", "instid", "codditt")]
[Table("TTGEFICH")]
public partial class TTGEFICH
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int fd_codchia { get; set; }

    /// <summary>
    /// dat chiamata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime fd_datchia { get; set; }

    /// <summary>
    /// data chiusura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? fd_datchiu { get; set; }

    /// <summary>
    /// cod anagra associato al lead (o conto di fatt. se diverso da zero, prioritariamente)
    /// </summary>
    public int fd_conto { get; set; }

    /// <summary>
    /// cod dest. div.
    /// </summary>
    public int fd_coddest { get; set; }

    /// <summary>
    /// descr di an_descr1
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? fd_descr1 { get; set; }

    /// <summary>
    /// oggetto chiamata
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fd_oggetto { get; set; }

    /// <summary>
    /// somma valore righe di attconsc ... di quella chiamata
    /// </summary>
    [Column(TypeName = "money")]
    public decimal fd_totdoc { get; set; }

    /// <summary>
    /// riga selezionata (?)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fd_flsel { get; set; } = null!;

    /// <summary>
    /// da anagra
    /// </summary>
    public short fd_codpaga { get; set; }

    /// <summary>
    /// da tabpaga
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? fd_despaga { get; set; }

    public int fd_opresp { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? fd_desoresp { get; set; }

    public int fd_opinc { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? fd_desopinc { get; set; }

    /// <summary>
    /// status chiamata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fd_status { get; set; } = null!;

    /// <summary>
    /// cod. articolo oggetto delkla chiamat (modello del prodotto che ha il problema a cui il prb si riferisce)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? fd_codart { get; set; }

    /// <summary>
    /// descrizione articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fd_descr { get; set; }

    /// <summary>
    /// Cod. tipo chiamata (-&gt;tabtchi)
    /// </summary>
    public short fd_codtchi { get; set; }

    /// <summary>
    /// Descrizione tipo chiamata
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? fd_destchi { get; set; }

    /// <summary>
    /// cod. causale chiusura/sospensione (-&gt;tabmsos)
    /// </summary>
    public short fd_codmsos { get; set; }

    /// <summary>
    /// Descrizione causale chiusura/sospensione
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? fd_desmsos { get; set; }

    /// <summary>
    /// numero contratto di assistenza
    /// </summary>
    public int fd_numcontr { get; set; }

    /// <summary>
    /// numero id. prepagato (futuro)
    /// </summary>
    public int fd_idprepag { get; set; }

    /// <summary>
    /// n. commessa
    /// </summary>
    public int fd_commeca { get; set; }

    /// <summary>
    /// Descrizione commessa
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? fd_codescr1 { get; set; }

    /// <summary>
    /// Note chimata &apos; da adesso in poi sono dati di attconsc #######
    /// </summary>
    [Unicode(false)]
    public string? fd_note { get; set; }

    /// <summary>
    /// data esecuzione (attconsc)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? fd_acdataesec { get; set; }

    /// <summary>
    /// ora  esec.  (attconsc)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal fd_acoraesec { get; set; }

    /// <summary>
    /// descr. attività (sintetica)  (attconsc)  (MODIFICABILE )
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string fd_acoggetto { get; set; } = null!;

    /// <summary>
    /// cod. tipo attività
    /// </summary>
    public short fd_accodtaco { get; set; }

    /// <summary>
    /// Descrizione tipo attività
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? fd_acdestaco { get; set; }

    /// <summary>
    /// operatore incaricato che ha svolto l&apos;operazione (organig, della ditta), 1 solo, da cui , poi, codcope
    /// </summary>
    public int fd_acopinc { get; set; }

    /// <summary>
    /// Descrizione operatore incaricato
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? fd_acdesopinc { get; set; }

    /// <summary>
    /// cod. centro di costo CA (MODIFICABILE )
    /// </summary>
    public short fd_accodcena { get; set; }

    /// <summary>
    /// Descrizione centro C.A.
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? fd_acdescena { get; set; }

    /// <summary>
    /// Note (attconsc)  (MODIFICABILE)
    /// </summary>
    [Unicode(false)]
    public string? fd_acnote { get; set; }

    /// <summary>
    /// id att. consuntiva (attconsc)
    /// </summary>
    [Key]
    public int fd_codattc { get; set; }

    /// <summary>
    /// Cod. Linea
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string fd_codcfam { get; set; } = null!;

    /// <summary>
    /// Descr. Linea
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? fd_descfam { get; set; }

    /// <summary>
    /// id att. preventivo (attprevc)
    /// </summary>
    public int fd_codattp { get; set; }

    /// <summary>
    /// Status per fatturazione (N= non fatturare, S= da fatturare, I=in attesa di informazioni, A= da analizzare)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fd_statusfatt { get; set; } = null!;

    /// <summary>
    /// Note per status fatturazione
    /// </summary>
    [Unicode(false)]
    public string? fd_notefatt { get; set; }

    /// <summary>
    /// Data ultimo aggiorn. (e ora)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? fd_ultagg { get; set; }

    /// <summary>
    /// ID riga progetto collegata alla chiamata
    /// </summary>
    public int fd_ivmid { get; set; }
}
