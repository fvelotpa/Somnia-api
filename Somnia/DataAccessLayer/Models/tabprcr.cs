using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica ditta : progressivi registro cronologico prof.
/// </summary>
[PrimaryKey("codditt", "tb_escomp")]
[Table("tabprcr")]
public partial class tabprcr
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// eserc. competenza
    /// </summary>
    [Key]
    public short tb_escomp { get; set; }

    /// <summary>
    /// cod. tabella (sempre 1) (no descrizione)
    /// </summary>
    public short tb_codprcr { get; set; }

    /// <summary>
    /// Data ultima registrazione reg. cronologico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulrc { get; set; }

    /// <summary>
    /// n. ultima registrazione su registro cronologico
    /// </summary>
    public int tb_rgulrc { get; set; }

    /// <summary>
    /// n. ultima pagina su registro cronologico
    /// </summary>
    public int tb_pgulrc { get; set; }

    /// <summary>
    /// Progressivo colonna incassi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cassainc { get; set; }

    /// <summary>
    /// Progressivo colonna pagamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_cassapag { get; set; }

    /// <summary>
    /// Progressivo colonna banca prelevamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_bancapre { get; set; }

    /// <summary>
    /// Progressivo colonna banca versamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_bancaver { get; set; }

    /// <summary>
    /// Progressivo colonna terzi incassi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_terziinc { get; set; }

    /// <summary>
    /// Progressivo colonna terzi pagamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_terzipag { get; set; }

    /// <summary>
    /// Progressivo colonna ritenute
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ritenut { get; set; }

    /// <summary>
    /// Progressivo colonna iva compensi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivacomp { get; set; }

    /// <summary>
    /// Progressivo colonna iva acquisti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ivaacq { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr1 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 2
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr2 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr3 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr4 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr5 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr6 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr7 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr8 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr9 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr10 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr11 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr12 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr13 { get; set; }

    /// <summary>
    /// Progressivo colonna contropartita 1
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_contr14 { get; set; }

    /// <summary>
    /// Progressivo registro incassi/pagam. incassi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ipinc { get; set; }

    /// <summary>
    /// Progressivo registro incassi/pagam. netto
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ipnetto { get; set; }

    /// <summary>
    /// Progressivo registro incassi/pagam. spese anticipate
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ipspeant { get; set; }

    /// <summary>
    /// Progressivo registro incassi/pagam. ritenute
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ipriten { get; set; }

    /// <summary>
    /// Progressivo registro incassi/pagam. pagamenti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_ippag { get; set; }

    /// <summary>
    /// Data ultima registrazione reg. incassi/pag
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulrip { get; set; }

    /// <summary>
    /// n. ultima registrazione su registro incassi/pag
    /// </summary>
    public int tb_rgulrip { get; set; }

    /// <summary>
    /// n. ultima pagina su registro incassi/pag
    /// </summary>
    public int tb_pgulrip { get; set; }

    /// <summary>
    /// Data ultima registrazione reg. pagamenti
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tb_dtulrpa { get; set; }

    /// <summary>
    /// n. ultima registrazione su registro pagamenti
    /// </summary>
    public int tb_rgulrpa { get; set; }

    /// <summary>
    /// n. ultima pagina su registro pagamenti
    /// </summary>
    public int tb_pgulrpa { get; set; }

    /// <summary>
    /// Progr. Riga ultima stampa def. registro cronologico
    /// </summary>
    public int tb_riulrc { get; set; }

    /// <summary>
    /// Progr. Riga ultima stampa def. registro incassi/pagamenti
    /// </summary>
    public int tb_riulrip { get; set; }

    /// <summary>
    /// Progr. Riga ultima stampa def. registro pagamenti
    /// </summary>
    public int tb_riulrpa { get; set; }
}
