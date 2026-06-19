using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("fecustom")]
public partial class fecustom
{
    [Key]
    public int fc_progr { get; set; }

    /// <summary>
    /// Eventuale filtro ditta (* = tutte)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Eventuale filtro conto cliente (0 = tutti)
    /// </summary>
    public int fc_conto { get; set; }

    /// <summary>
    /// Eventuale filtro sul tipo documento (* = tutti)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string fc_tipork { get; set; } = null!;

    /// <summary>
    /// Eventuale filtro sul tipo bolla/fattura (0 = tutti)
    /// </summary>
    public short fc_tipobf { get; set; }

    /// <summary>
    /// Tabella di Business da cui prelevare il dato, tra quelle gestite da questa funzionalità
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string fc_tabellabus { get; set; } = null!;

    /// <summary>
    /// Campo della tabella di Business da cui prelevare il dato, tra quelle gestite da questa funzionalità
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string fc_campobus { get; set; } = null!;

    /// <summary>
    /// Nome tabella della fattura elettronica in cui riversare il dato (tra quelle gestite da questa funzionalità)
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string fc_tabellafe { get; set; } = null!;

    /// <summary>
    /// Nome campo della tabella della fattura elettronica in cui riversare il dato (tra quelli gestiti da questa funzionalità)
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string fc_campofe { get; set; } = null!;

    /// <summary>
    /// Nome da assegnare al TAG (solo per femovmag, femovmagex, femovmagart)
    /// </summary>
    [StringLength(35)]
    [Unicode(false)]
    public string? fc_nometag { get; set; }

    /// <summary>
    /// Data inizio validità (rispetto alla data del documento in cui deve essere isnerito il dato personalizzato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime fc_datini { get; set; }

    /// <summary>
    /// Data fine validità (rispetto alla data del documento in cui deve essere isnerito il dato personalizzato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime fc_datfin { get; set; }

    /// <summary>
    /// Ordinamento di esecuzione
    /// </summary>
    public short fc_order { get; set; }

    /// <summary>
    /// Query
    /// </summary>
    [Unicode(false)]
    public string? fc_query { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? fc_note { get; set; }
}
