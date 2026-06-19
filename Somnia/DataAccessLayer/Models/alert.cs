using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamenti tra anagr. CFS ditta  e riclasif.
/// </summary>
[PrimaryKey("ale_id", "codditt")]
public partial class alert
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id alerting (numeratore &apos;AL&apos;, per ditta)
    /// </summary>
    [Key]
    public int ale_id { get; set; }

    /// <summary>
    /// mittente (operat)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ale_mitt { get; set; } = null!;

    /// <summary>
    /// destinatario (operat)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ale_dest { get; set; }

    /// <summary>
    /// destinatario (nome macchina)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ale_destmach { get; set; }

    /// <summary>
    /// data ora generazione dell&apos;alert
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ale_dataora { get; set; }

    /// <summary>
    /// id. di alesets originario
    /// </summary>
    public int ale_alsid { get; set; }

    /// <summary>
    /// descrizioen messaggio alert
    /// </summary>
    [Unicode(false)]
    public string? ale_descr { get; set; }

    /// <summary>
    /// Tipo ALert (P=pop-up M=e-mail C=attività crm A=att.cust-serv E=esecuzione funzione/script Z=altro W=Modello Workflow S=Mail Specifiche)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ale_tipoal { get; set; } = null!;

    /// <summary>
    /// Priorità (1=normale, 0.5 bassa, 2 = alta)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ale_prior { get; set; }

    /// <summary>
    /// alert ricevuto dall&apos;utente S/N (per i pop-up soprattutto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ale_ricevuto { get; set; } = null!;

    /// <summary>
    /// e-mail del destinatario
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ale_email { get; set; }
}
