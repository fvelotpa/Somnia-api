using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// DWHE : importazione dati esterni , impost. per  scenario e per ditta
/// </summary>
[PrimaryKey("sce_codscen", "codditt", "sce_progr")]
[Table("dwimpsce")]
public partial class dwimpsce
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// cod scenario (in fase di estrazione)
    /// </summary>
    [Key]
    public short sce_codscen { get; set; }

    /// <summary>
    /// progressivo (id numerico del folgio di excel, o della tabella aggiuntiva da leggere, associato alla ditta/scenario)
    /// </summary>
    [Key]
    public int sce_progr { get; set; }

    /// <summary>
    /// tipoe stensione E=foglio di excel A=tabella access, S=tabella/vista sql server
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sce_tipoext { get; set; } = null!;

    /// <summary>
    /// path completo di rete del folgio di excel da leggere (o del mdb) (se E or A)
    /// </summary>
    [StringLength(255)]
    public string? sce_nomfile { get; set; }

    /// <summary>
    /// nome tabella o vista se access o sql server (o nomepagina/tab se foglio di excel)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sce_nomtab { get; set; }

    /// <summary>
    /// descrizione dell&apos;aggiunta per quello scenario/ditta
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sce_descr { get; set; }

    /// <summary>
    /// id riga (solo per folgi di excel) iniziale (prima riga buona di dati)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? sce_rigain { get; set; }

    /// <summary>
    /// data inziiale per la cancellazioen di dwarehe in fase di riestrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sce_datini { get; set; }

    /// <summary>
    /// data finale  per la cancellazioen di dwarehe in fase di riestrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sce_datfin { get; set; }

    /// <summary>
    /// Versione di excel o access
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? sce_versexclacc { get; set; }

    /// <summary>
    /// Stringa di connessione (per tabelle SQL)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sce_connstr { get; set; }
}
