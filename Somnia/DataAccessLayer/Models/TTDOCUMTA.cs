using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "doc_progr", "codditt")]
[Table("TTDOCUMTAS")]
public partial class TTDOCUMTA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Id. del documento
    /// </summary>
    [Key]
    public int doc_progr { get; set; }

    /// <summary>
    /// N. Commessa
    /// </summary>
    public int doc_commeca { get; set; }

    /// <summary>
    /// Num. progressivo task nella commessa
    /// </summary>
    public int doc_taskid { get; set; }

    /// <summary>
    /// nome sottocartella dove va inserito
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? doc_cartella { get; set; }

    /// <summary>
    /// nome del doc. modello (dot)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? doc_nomemod { get; set; }

    /// <summary>
    /// nome del doc da generare
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? doc_nomedoc { get; set; }

    /// <summary>
    /// cod. dell&apos;interlocutore destinatario (organig)
    /// </summary>
    public int doc_coddest1 { get; set; }

    /// <summary>
    /// cod. dell&apos;interlocutore destinatario (organig)
    /// </summary>
    public int doc_coddest2 { get; set; }

    /// <summary>
    /// cod. dell&apos;interlocutore destinatario (organig)
    /// </summary>
    public int doc_coddest3 { get; set; }

    /// <summary>
    /// cod. dell&apos;interlocutore destinatario per conoscenza
    /// </summary>
    public int doc_codcc1 { get; set; }

    /// <summary>
    /// cod. dell&apos;interlocutore destinatario per conoscenza
    /// </summary>
    public int doc_codcc2 { get; set; }

    /// <summary>
    /// cod. dell&apos;interlocutore destinatario per conoscenza
    /// </summary>
    public int doc_codcc3 { get; set; }

    /// <summary>
    /// cod. dell&apos;interlocutore destinatario per conoscenza
    /// </summary>
    public int doc_codcc4 { get; set; }

    /// <summary>
    /// Tipo di trasmiss. messaggi  (S=e-mail, N=fax, W=winfax, A=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string doc_usaem1 { get; set; } = null!;

    /// <summary>
    /// Tipo di trasmiss. messaggi  (S=e-mail, N=fax, W=winfax, A=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string doc_usaem2 { get; set; } = null!;

    /// <summary>
    /// Tipo di trasmiss. messaggi  (S=e-mail, N=fax, W=winfax, A=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string doc_usaem3 { get; set; } = null!;

    /// <summary>
    /// Tipo di trasmiss. messaggi  (S=e-mail, N=fax, W=winfax, A=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string doc_usacc1 { get; set; } = null!;

    /// <summary>
    /// Tipo di trasmiss. messaggi  (S=e-mail, N=fax, W=winfax, A=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string doc_usacc2 { get; set; } = null!;

    /// <summary>
    /// Tipo di trasmiss. messaggi  (S=e-mail, N=fax, W=winfax, A=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string doc_usacc3 { get; set; } = null!;

    /// <summary>
    /// Tipo di trasmiss. messaggi  (S=e-mail, N=fax, W=winfax, A=altro)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string doc_usacc4 { get; set; } = null!;

    /// <summary>
    /// eseguito (S/C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string doc_flevas { get; set; } = null!;

    /// <summary>
    /// data compilazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? doc_datacomp { get; set; }

    /// <summary>
    /// nome operatore che ha eseguito l&apos;operazione
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? doc_opnome { get; set; }

    /// <summary>
    /// Oggetto
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? doc_oggetto { get; set; }

    /// <summary>
    /// Rif. cliente
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? doc_rifcli { get; set; }

    /// <summary>
    /// num interno di protocollo (alfa)
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string doc_protoca { get; set; } = null!;

    /// <summary>
    /// num interno di protocollo (numerico)
    /// </summary>
    public int doc_protocn { get; set; }

    /// <summary>
    /// num prot. anno
    /// </summary>
    public short doc_protanno { get; set; }

    /// <summary>
    /// descriz. degli allegati
    /// </summary>
    [Unicode(false)]
    public string? doc_allegati { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? doc_descodd1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? doc_descodd2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? doc_descodd3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? doc_descodc1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? doc_descodc2 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? doc_descodc3 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? doc_descodc4 { get; set; }

    /// <summary>
    /// Invio automatico ai destinatari N=no R=al rilascio E=all&apos;evasione A=avvio del task
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string doc_invaut { get; set; } = null!;
}
