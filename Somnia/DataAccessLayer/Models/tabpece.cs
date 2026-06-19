using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Personalizzazione cespiti
/// </summary>
[Table("tabpece")]
public partial class tabpece
{
    /// <summary>
    /// Cod. (1 sempre)
    /// </summary>
    [Key]
    public short tb_codpece { get; set; }

    /// <summary>
    /// caus. mov. cespiti ammortamento  (tabcamc)
    /// </summary>
    public short tb_camcamno { get; set; }

    /// <summary>
    /// caus.mov. cespiti plusvalenza
    /// </summary>
    public short tb_camcplus { get; set; }

    /// <summary>
    /// caus.mov. cespiti minusvalenza
    /// </summary>
    public short tb_camcminus { get; set; }

    /// <summary>
    /// caus.mov. cespiti creazione cespite manutenz. e riparaz.
    /// </summary>
    public short tb_camccrmanut { get; set; }

    /// <summary>
    /// gruppo/specie/punto cespite manutenz. e riparazione (tabpuce)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string tb_grsppumanut { get; set; } = null!;

    /// <summary>
    /// Valore minimo beni spesabili (corrisp. al milione)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valminspes { get; set; }

    /// <summary>
    /// Valore massimo incremento ultima quota
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tb_valmaxincuq { get; set; }

    /// <summary>
    /// Tipo rilev. plus/minisvalenze F=fine anno V=all&apos;atto della vendita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_rilevplus { get; set; } = null!;

    /// <summary>
    /// Controlla quota (amm. fisc.) su cespiti venduti , che non sia inf. al 50% (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_contrqsuven { get; set; } = null!;

    /// <summary>
    /// Calcolo a giorni su beni immaterial, amm. fiscali i (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_calcggimm { get; set; } = null!;

    /// <summary>
    /// Tipo calcolo quota su cespiti venduti, amm.fisc. :  R=ragg. a giorni I=intera (anno)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcalcqvend { get; set; } = null!;

    /// <summary>
    /// Tipo calcolo abbattimento amm. fiscale (S=abbatte del 50% nel 1.o anno di ammoprtamn /N=non abbatte C=vedi singolo cesp.) nb: vale solo per le imprese
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcalcabb { get; set; } = null!;

    /// <summary>
    /// Tipo calcolo ragguaglio a gg per i professionisti, amm. fiscali (S=si ragguaglia per attività cessate o iniziate nell&apos;anno N=non ragguagliare)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcalcraggpr { get; set; } = null!;

    /// <summary>
    /// Calcolo a giorni su beni immaterial, amm. civ. (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_calcggimmciv { get; set; } = null!;

    /// <summary>
    /// Tipo calcolo quota su cespiti venduti, amm.civil :  R=ragg. a giorni I=intera (anno)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcalcqvendciv { get; set; } = null!;

    /// <summary>
    /// Tipo calcolo abbattimento amm.civ. (S=abbatte del 50% nel 1.o anno di ammoprtamn /N=non abbatte C=vedi categoria cesp.) nb: vale solo per le imprese
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcalcabbciv { get; set; } = null!;

    /// <summary>
    /// Tipo calcolo ragguaglio a gg per i professionisti, amm. civ. (S=si ragguaglia per attività cessate o iniziate nell&apos;anno N=non ragguagliare)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcalcraggprciv { get; set; } = null!;

    /// <summary>
    /// Tipo calcolo ragguaglio a gg per le aziende, amm. civil. (S=si ragguaglia per attività cessate o iniziate nell&apos;anno N=non ragguagliare)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tpcalcraggazciv { get; set; } = null!;

    /// <summary>
    /// Ripartisci a metà valore residuo da ammortizzare tra  amm. normale ed amm. anticipato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ripartresiduo { get; set; } = null!;

    /// <summary>
    /// Cod. controp. cespite manut. e rip. sup al 5%
    /// </summary>
    public short tb_contrmanrip { get; set; }

    /// <summary>
    /// Cod. iva &apos;fuori campo iva&apos;
    /// </summary>
    public short tb_codivafc { get; set; }

    /// <summary>
    /// Causale cont. ammortamento ditte ordinarie e profes. con inc.pag (-&gt;TABCAUC)
    /// </summary>
    public short tb_caucamord { get; set; }

    /// <summary>
    /// Causale cont. ammortamento ditte semplificate
    /// </summary>
    public short tb_caucamsep { get; set; }

    /// <summary>
    /// Causale plusvalenze ditte ordinarie e profes. con inc.pag
    /// </summary>
    public short tb_caucplus { get; set; }

    /// <summary>
    /// Causale plusvalenze ditte semplificate
    /// </summary>
    public short tb_caucplussep { get; set; }

    /// <summary>
    /// Causale minusvalenze ditte ordinarie e profes. con inc.pag
    /// </summary>
    public short tb_caucminus { get; set; }

    /// <summary>
    /// Causale minusvalenze ditte semplificate
    /// </summary>
    public short tb_caucminussep { get; set; }

    /// <summary>
    /// S/N visualizza tutti i tipi di ammortamento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ammvisall { get; set; } = null!;
}
