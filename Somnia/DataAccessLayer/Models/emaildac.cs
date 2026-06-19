using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Email , cartelle accessi (CRM2)
/// </summary>
[PrimaryKey("eda_mailserver", "eda_cartella", "eda_operat", "codditt")]
[Table("emaildac")]
public partial class emaildac
{
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Indirizzo email proprietario del messaggio (chi ha contattato il server nelle mail ricevute) (proprietario della cartella)
    /// </summary>
    [Key]
    [StringLength(255)]
    [Unicode(false)]
    public string eda_mailserver { get; set; } = null!;

    /// <summary>
    /// nome cartella della posta (percorso completo -&gt; emails)
    /// </summary>
    [Key]
    [StringLength(255)]
    public string eda_cartella { get; set; } = null!;

    /// <summary>
    /// nome operatore con accesso alla cartella (tra cui il proprietario) (operat)
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string eda_operat { get; set; } = null!;

    /// <summary>
    /// solo lettura? (se S non consente di cancellare la mail o fare altre attività sulle mail contenute)
    /// </summary>
    [StringLength(85)]
    [Unicode(false)]
    public string eda_readonly { get; set; } = null!;
}
