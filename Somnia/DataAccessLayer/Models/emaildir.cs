using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Email , cartelle (CRM2)
/// </summary>
[PrimaryKey("ed_mailserver", "ed_cartella", "codditt")]
[Table("emaildir")]
[Index("ed_liv1", Name = "emaildir_keysec")]
public partial class emaildir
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
    public string ed_mailserver { get; set; } = null!;

    /// <summary>
    /// nome cartella della posta (percorso completo -&gt; emails)
    /// </summary>
    [Key]
    [StringLength(255)]
    public string ed_cartella { get; set; } = null!;

    /// <summary>
    /// livello 1
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ed_liv1 { get; set; }

    /// <summary>
    /// livello 2
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ed_liv2 { get; set; }

    /// <summary>
    /// livello 3
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ed_liv3 { get; set; }

    /// <summary>
    /// Protocollo IMAP: id creato da bus per verificare se la folder è cambiata dall&apos;ultima sincronizzazione
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string? ed_imapchecksum { get; set; }

    /// <summary>
    /// Tipo cartella &apos; &apos;= generica, A = posta in arrivo, U = posta in uscita, I = Posta inviata, B = Bozze, C = Cestino
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ed_tipo { get; set; } = null!;
}
