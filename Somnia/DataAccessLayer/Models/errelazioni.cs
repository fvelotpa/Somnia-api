using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("errelazioni")]
public partial class errelazioni
{
    /// <summary>
    /// Progressivo relazione
    /// </summary>
    [Key]
    public int erl_id { get; set; }

    /// <summary>
    /// Descrizione Relazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? erl_descr { get; set; }

    /// <summary>
    /// Tabella principale di business
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string erl_tabprinc { get; set; } = null!;

    /// <summary>
    /// Tabella collegata all&apos;entità principale
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string erl_tabsec { get; set; } = null!;

    /// <summary>
    /// Tipo di relazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string erl_relaz { get; set; } = null!;

    /// <summary>
    /// Relazione Personalizzata
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string erl_pers { get; set; } = null!;

    /// <summary>
    /// Relazione per ditta
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string erl_perditta { get; set; } = null!;

    /// <summary>
    /// Tipo (Implicita/Esplicita)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string erl_tipo { get; set; } = null!;

    /// <summary>
    /// Database tabella principale (A=Procedura;D=Azienda)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string erl_dbtabprinc { get; set; } = null!;

    /// <summary>
    /// Database tabella collegata (A=Procedura;D=Azienda)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string erl_dbtabsec { get; set; } = null!;

    /// <summary>
    /// Collegamento ad ID oggetto
    /// </summary>
    public int erl_eogid { get; set; }

    /// <summary>
    /// Condizione di esecuzione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? erl_condesec { get; set; }
}
