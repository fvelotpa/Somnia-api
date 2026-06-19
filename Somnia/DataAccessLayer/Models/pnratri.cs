using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "pnr_progr")]
public partial class pnratri
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo di riga
    /// </summary>
    [Key]
    public int pnr_progr { get; set; }

    /// <summary>
    /// Codice sezionale contabile
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string pnr_codseco { get; set; } = null!;

    /// <summary>
    /// Data rilevazione/inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pnr_datins { get; set; }

    /// <summary>
    /// Operatore inserimento/ultima modifica
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? pnr_opnome { get; set; }

    /// <summary>
    /// Data/ora ultima modifica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pnr_ultagg { get; set; }

    /// <summary>
    /// Data registrazione (da BNCGPRIN)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pnr_datreg { get; set; }

    /// <summary>
    /// Numero registrazione (da BNCGPRIN)
    /// </summary>
    public int pnr_numreg { get; set; }

    /// <summary>
    /// Riga registrazione (da BNCGPRIN)
    /// </summary>
    public short pnr_riga { get; set; }

    /// <summary>
    /// Tipo documento (da BNVEPNFA)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pnr_tipodoc { get; set; } = null!;

    /// <summary>
    /// Anno documento (da BNVEPNFA)
    /// </summary>
    public short pnr_annodoc { get; set; }

    /// <summary>
    /// Serie documento (da BNVEPNFA)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pnr_seriedoc { get; set; } = null!;

    /// <summary>
    /// Numero documento (da BNVEPNFA)
    /// </summary>
    public int pnr_numdoc { get; set; }

    /// <summary>
    /// Tipo generazione rk (A = automatica; M = manuale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pnr_tipogen { get; set; } = null!;

    /// <summary>
    /// Conto costo/ricavo
    /// </summary>
    public int pnr_costoric { get; set; }

    /// <summary>
    /// Conto rateo da usare per nuove registrazioni (se 0 al momento dell&apos;utilizzo verrà preso quello di anagra o tabpecg)
    /// </summary>
    public int pnr_contorat { get; set; }

    /// <summary>
    /// Conto risconto da usare per nuove registrazioni (se 0 al momento dell&apos;utilizzo verrà preso quello di anagra o tabpecg)
    /// </summary>
    public int pnr_contoris { get; set; }

    /// <summary>
    /// Conto cliente/fornitore (es. intestatario della fattura)
    /// </summary>
    public int pnr_cliforn { get; set; }

    /// <summary>
    /// Descrizione libera/annotazioni
    /// </summary>
    [Unicode(false)]
    public string? pnr_note { get; set; }

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pnr_importo { get; set; }

    /// <summary>
    /// Dare/Avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pnr_darave { get; set; } = null!;

    /// <summary>
    /// Rateo (R) o risconto (S) 
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pnr_ratris { get; set; } = null!;

    /// <summary>
    /// Data inizio periodo di competenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pnr_datini { get; set; }

    /// <summary>
    /// Data fine periodo di competenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pnr_datfin { get; set; }

    /// <summary>
    /// Esercizio di competenza della reg. contabile
    /// </summary>
    public short pnr_escomp { get; set; }

    /// <summary>
    /// Genera registrazioni di fine esercizio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pnr_fineser { get; set; } = null!;

    /// <summary>
    /// Genera registrazioni di inizio esercizio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pnr_inieser { get; set; } = null!;

    /// <summary>
    /// Genera registrazioni infra-esercizio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pnr_infraeser { get; set; } = null!;

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pnr_datdoc { get; set; }

    /// <summary>
    /// Numero Protocollo acq
    /// </summary>
    public int pnr_numpro { get; set; }

    /// <summary>
    /// alfa (serie) protocollo acq
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pnr_alfpro { get; set; } = null!;
}
